# GitHub MCP Server: README + Installation Guide
<!-- session: 07-mcp-acp-tool-calling · estimated read: ~10 min -->

**What this covers:** What the GitHub MCP server exposes, how to install and configure it for Claude Code, the tools it provides, token handling, and the gotchas worth knowing before you install it during the session.

---

## What the GitHub MCP server does

The GitHub MCP server is an MCP server — a separate process — that exposes GitHub's REST and GraphQL APIs as MCP tools. Once installed, your agent gains the ability to:

- Read issues, pull requests, comments, and commits.
- Create issues, post PR comments, open PRs, add labels.
- Search code, issues, and PRs across repositories.
- Inspect workflow runs, checks, and releases.

From the agent's perspective, these are just tools it can call — `get_issue`, `list_pull_requests`, `create_issue`, and so on. From GitHub's perspective, every call is authenticated by a token you provide.

The specific tool names and arguments are defined by the server's schema. The server exposes them; the agent consumes them. You don't author any of it.

---

## Installing for Claude Code

Claude Code reads MCP server configuration from a file in your repo (for project-scoped servers) or your home directory (for user-scoped servers). The canonical locations:

- **Project scope** — `.mcp.json` at the repo root. Committed, team-shared.
- **User scope** — `~/.claude/mcp.json` (or your tool's equivalent). Personal.

A minimal project-scoped config to install GitHub MCP:

```json
{
  "mcpServers": {
    "github": {
      "command": "docker",
      "args": [
        "run", "-i", "--rm",
        "-e", "GITHUB_PERSONAL_ACCESS_TOKEN",
        "ghcr.io/github/github-mcp-server"
      ],
      "env": {
        "GITHUB_PERSONAL_ACCESS_TOKEN": "${GITHUB_PERSONAL_ACCESS_TOKEN}"
      }
    }
  }
}
```

What's happening:

- The `command` is how the host launches the server. In this case, `docker run` with the official image.
- `args` runs the container in stdio mode (interactive, removes on exit).
- `env` passes the token from your shell environment into the container.
- `${GITHUB_PERSONAL_ACCESS_TOKEN}` is a substitution — the host reads it from your env, not from the file.

The actual config syntax varies across tool versions. Check the GitHub MCP server README and the Claude Code MCP docs for the exact shape current to your setup.

---

## Install alternatives

The GitHub MCP server ships in multiple forms:

- **Docker image** (`ghcr.io/github/github-mcp-server`) — easiest, no local install of the binary.
- **Native binary** — download and run directly. Faster startup than Docker.
- **npm / package manager** — depending on the server's distribution channel.

For team consistency, Docker is the safest default — your teammates run the same image regardless of OS. For individual speed, the native binary wins.

Your `.mcp.json` records which install method you're on. If you switch from Docker to native, update the file and commit.

---

## What tools the server exposes

The exact tool list varies by version. A representative slice of what you'll see:

**Read-only:**
- `get_issue` — fetch a single issue by number.
- `list_issues` — list issues with filters (state, labels, assignee).
- `get_pull_request` — fetch a PR, including diff.
- `list_pull_requests` — list PRs with filters.
- `get_commit` — fetch a commit.
- `search_code` — search across code in a repo.
- `get_file_contents` — read a file at a path and ref.

**Write:**
- `create_issue` — open an issue.
- `comment_on_issue` / `comment_on_pr` — post a comment.
- `create_pull_request` — open a PR.
- `update_issue` — change state, labels, assignees.

**Workflow / meta:**
- `list_workflow_runs`, `get_check_run`, etc.

The tools your token can invoke depend on your token's scopes (Pre-read 5). A read-only token can call `get_issue` but will fail `create_issue` with a 403.

---

## Token handling

One rule: **never commit the token.** Not in `.mcp.json`, not in `.env`, not in a test fixture. Tokens are secrets. `.mcp.json` is committed and public to your team.

The pattern in the config above uses `${GITHUB_PERSONAL_ACCESS_TOKEN}` as a substitution marker. The host reads the value from your shell env at server-launch time:

```
# In your shell profile or .envrc (gitignored)
export GITHUB_PERSONAL_ACCESS_TOKEN="ghp_xxx..."
```

For teams, document the env var in a `docs/mcp-setup.md` — tell new teammates which env var to set and where to create the token. Never paste tokens in Slack, email, or the repo.

Rotation is part of the hygiene. Tokens expire (or should); scheduled rotation keeps leaks short-lived.

---

## Verifying the install

After you update `.mcp.json`, your tool usually picks the server up on restart. Three quick checks:

- **Server appears in the MCP list.** Claude Code shows registered servers in its UI/logs. If `github` isn't there, the config didn't parse — check JSON syntax and `mcpServers` key spelling.
- **Tools are discoverable.** Ask the agent: "What MCP tools are available?" It should list GitHub tools like `get_issue`, `list_pull_requests`.
- **A tool call succeeds.** Ask: "Get issue #1 from `<owner>/<repo>`." If the token is scoped correctly, you get the issue back. If not, you get a 403 — which is diagnostic, not a failure of MCP itself.

If something breaks, refer to Pre-read 3's lifecycle diagram to find the right stage to debug.

---

## Scoping the server's behavior

Even with a scoped token, you can tighten further by restricting which tools the agent calls through permissions (Session 5):

```json
{
  "permissions": {
    "allow": [
      "mcp__github__get_issue",
      "mcp__github__list_issues",
      "mcp__github__list_pull_requests"
    ],
    "ask": [
      "mcp__github__create_issue",
      "mcp__github__comment_on_pr"
    ],
    "deny": [
      "mcp__github__delete_*",
      "mcp__github__update_issue"
    ]
  }
}
```

The pattern matches MCP tool names using a `mcp__<server>__<tool>` convention (exact pattern varies by tool — verify against your host's docs). Permissions and token scope are two layers — use both.

---

## Common mistakes

- **Using a broad token "just for this session."** You'll forget. Start scoped.
- **Hardcoding the token in `.mcp.json`.** Committed repos + committed tokens = credential leaks on GitHub, which are then rotated and embarrassing. Env vars only.
- **Skipping the verification step.** If you don't confirm the server appears and a tool call works, you'll hit the failure mid-session.
- **Assuming the Docker image is cached.** First launch pulls the image; budget a minute on first run.
- **Treating every GitHub MCP failure as "MCP is broken."** Most failures are token-scope or rate-limit — GitHub-side issues, not MCP-side.

---

## Key Takeaways

- The GitHub MCP server is a separate process that exposes GitHub's API as MCP tools. Install via `.mcp.json` (project scope) with a Docker or native-binary launcher. The exact shape varies by version — follow the server's README.
- Never commit tokens. Use env-var substitution (`${GITHUB_PERSONAL_ACCESS_TOKEN}`), document the var in a setup guide, and rotate periodically. Scope the token tightly (Pre-read 5).
- Permissions (Session 5) and token scope are two layers, not one. Use both: the token restricts what GitHub will *let* the server do; permissions restrict which tools the agent is *allowed* to call without asking.

---

## External References

> These links are supplementary — not required reading before the session.

- **GitHub MCP server repo** — official install instructions and configuration reference · https://github.com/github/github-mcp-server `[verify URL]`
- **Anthropic — Claude Code MCP configuration** — how MCP servers are wired into Claude Code · https://docs.anthropic.com/en/docs/claude-code/mcp `[verify URL]`
- **GitHub — creating a personal access token** — token creation UI and scope reference · https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens

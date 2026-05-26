# Scoping a GitHub Token to Least Privilege
<!-- session: 07-mcp-acp-tool-calling · estimated read: ~5 min -->

**What this covers:** The narrowest GitHub token scope that lets the GitHub MCP server do its job for this session, and the token-hygiene rules that apply beyond the session.

---

## Why scope matters

A GitHub personal access token is a bearer credential — whoever holds it can act as you until it's revoked. A token with full `repo` access can read private repos, push to any branch, delete tags, and wipe your forks. If that token ends up in a log, a pastebin, or a public Gist, you have a real incident.

Least-privilege scoping shrinks the blast radius. A token scoped to "read public issues only" cannot wipe your repos even if it leaks. Scope first, trust second.

---

## Choose fine-grained over classic

GitHub offers two token types:

- **Classic PAT** — scopes apply to *all* your repos. Powerful, coarse.
- **Fine-grained PAT** — scopes restricted to *specific repositories* you pick. Narrower.

For MCP use, always prefer fine-grained. It lets you say "this token works on `my-org/devlog` only, nowhere else." That's the default-safe position.

Fine-grained tokens also force you to set an expiration. That's a feature, not a friction — expiry limits leak blast radius.

---

## What the session needs

The session's hands-on has you:

1. Fetch issues and PRs from your sandbox repo.
2. Post a comment on a PR.
3. (Optional) Open an issue.

That's the scope budget. Translate to GitHub's fine-grained permissions:

- **Contents: Read** — needed to read code if the agent inspects files via MCP. (Skip if you're not using `get_file_contents` in the session.)
- **Issues: Read and write** — needed to read issues and post issue comments / open issues.
- **Pull requests: Read and write** — needed to read PRs, read diffs, and post PR review comments.
- **Metadata: Read** — required by GitHub for any fine-grained token; included automatically.

Notice what's *not* in the list:

- No **Actions** access — you're not running workflows.
- No **Administration** — not changing repo settings.
- No **Secrets** — not reading or modifying secrets.
- No **Workflows** — not editing workflow files.
- No **Packages** — not touching registries.

If you don't need it for the session, don't include it. You can always add scopes later with a new token; you can't un-leak a broad one.

---

## Creating the token

On github.com:

1. Go to **Settings → Developer settings → Personal access tokens → Fine-grained tokens → Generate new token**.
2. Give it a descriptive name: `devlog-mcp-session-07`.
3. Set expiration to the shortest sensible window — 30 days is a fine default for a session token.
4. Under **Repository access**, choose **Only select repositories** and pick the sandbox repo (or the specific set) you'll use.
5. Under **Repository permissions**, set:
   - Contents: **Read-only** (or skip if not needed).
   - Issues: **Read and write**.
   - Pull requests: **Read and write**.
6. Click **Generate**.
7. Copy the token *once* — GitHub won't show it again. Paste it into your shell env or secret manager immediately.

Exact UI paths drift over time. If the flow looks different, the GitHub docs stay authoritative.

---

## Where to store it

Never commit the token. The `.mcp.json` config references it via env var:

```json
"env": {
  "GITHUB_PERSONAL_ACCESS_TOKEN": "${GITHUB_PERSONAL_ACCESS_TOKEN}"
}
```

Set the env var in your shell environment — your profile, an `.envrc` file (with `direnv`), or a secret manager:

```
# On macOS / Linux, in your shell profile:
export GITHUB_PERSONAL_ACCESS_TOKEN="github_pat_11..."
```

```
# On Windows (PowerShell):
$env:GITHUB_PERSONAL_ACCESS_TOKEN = "github_pat_11..."
```

If you use `.envrc`, make sure `.envrc` is in `.gitignore`. If you paste it into a shell history file, clear the history after the session.

---

## Rotation and revocation

Two rules:

- **Rotate on schedule.** 30-day tokens are a good default. Treat the expiry as a forcing function — if you haven't rotated, the token dies.
- **Revoke on suspicion.** If you think the token may have been exposed (pasted into a chat, shown in a screen-share, leaked in a log), revoke it immediately via Settings → Developer settings → Personal access tokens → Revoke. Generate a new one, update the env var.

Revocation is instant. Don't hesitate. The cost of revoking-and-regenerating is 60 seconds; the cost of ignoring a leak is an incident review.

---

## Team vs personal tokens

For team MCP setups, you have two patterns:

- **Per-developer tokens.** Each teammate creates their own fine-grained PAT, scoped to the same repos. Safer — one compromised token doesn't take down everyone's access. Standard for shared developer tooling.
- **Service account tokens.** One token on a shared bot account. Useful for automations (CI, scheduled jobs). Easier to audit in one place; riskier if leaked.

For the session and for day-to-day MCP use, per-developer tokens are the default. Service accounts come up in Session 8's scheduled-jobs context.

---

## Signs you over-scoped

If your token gets any of these errors, you over-scoped the other way (too narrow):

- `Resource not accessible by personal access token` — a permission's missing. Add it.
- `Must have admin rights` — you tried to do something fine-grained tokens can't do. Classic PAT or bot required.
- `403 Forbidden` on a read call — token doesn't include Read for that resource.

If you get *no* errors and the token works for everything, you may be over-scoped. Compare the actual tools your agent is calling to the scopes granted. Drop the unused scopes in the next rotation.

---

## Common mistakes

- **Using a classic PAT with full `repo` scope "because it's easier."** Easier until it leaks. The 2 extra minutes on fine-grained PAT pays for itself on day one.
- **Skipping expiration.** "Never" is not a valid value. Use 30 days, 60 days, or 90 days.
- **Pasting the token in Slack to share with a teammate.** They should generate their own. Each teammate has their own token.
- **Hardcoding the token in `.mcp.json`.** Env var only. The committed config refers to the env var; the env var lives on your machine.

---

## Key Takeaways

- Use a **fine-grained** personal access token scoped to **specific repositories** with the minimum scopes needed: `Issues: Read/Write`, `Pull requests: Read/Write`, `Contents: Read` (if needed), `Metadata: Read`. Set a short expiration (30 days).
- Never commit the token. Use env-var substitution in `.mcp.json` and set the variable in your shell profile, an ignored `.envrc`, or a secret manager. Each teammate generates their own token.
- Rotate on schedule; revoke on suspicion. The cost of generating a new token is 60 seconds; the cost of ignoring a leak is an incident.

---

## External References

> These links are supplementary — not required reading before the session.

- **GitHub — fine-grained personal access tokens** — scoping UI and repository restrictions · https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens#creating-a-fine-grained-personal-access-token
- **GitHub — scopes for OAuth apps and PATs** — reference table of all scopes · https://docs.github.com/en/apps/oauth-apps/building-oauth-apps/scopes-for-oauth-apps
- **NIST SP 800-53 AC-6 (Least Privilege)** — principle framing · https://csrc.nist.gov/projects/risk-management/sp800-53-controls

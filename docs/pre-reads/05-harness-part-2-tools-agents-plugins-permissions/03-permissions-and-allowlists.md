# Permissions and Allowlists: Least Privilege by Default
<!-- session: 05-harness-part-2-tools-agents-plugins-permissions · estimated read: ~10 min -->

**What this covers:** How the permissions model gates tool invocations, the allow/ask/deny semantics, allowlist pattern syntax, and the least-privilege defaults that prevent "allow all" from becoming "push to main by mistake."

---

## The model in one paragraph

Permissions are the gate between the agent and the world. When the agent wants to call a tool — `Bash`, `Edit`, `Write`, an MCP tool, whatever — the harness checks its permission configuration before executing. Each attempted call is either **allowed** (runs without asking), **asked** (the harness prompts you for approval), or **denied** (blocked outright). You configure which bucket each tool or pattern falls into.

Three properties matter:

- **Gate, not hint.** Permissions are enforced by the harness. The agent cannot override them.
- **Pattern-based.** You allow or deny by tool name *and* argument pattern, not just tool name. `Bash(npm test:*)` is allowed; `Bash(rm -rf:*)` is denied. Bash as a whole is neither.
- **Layered.** Settings merge across user scope, project scope, and local overrides. Project-scope denies win over user-scope allows.

---

## Allow, ask, deny

Every permission rule puts a tool or pattern into one of three states:

- **allow** — runs without prompting. Use for genuinely safe, frequent calls: `Read`, `Grep`, `git status`, `npm test`.
- **ask** — the harness prompts for approval before running. Use for anything ambiguous or rare. This is the sane default for most write operations.
- **deny** — blocked outright, no prompt. Use for destructive operations that should never happen unattended: `rm -rf`, `git push --force`, `npm publish`, credential reads.

A rough shape of a project-scope `settings.json` permissions block:

```json
{
  "permissions": {
    "allow": [
      "Read",
      "Grep",
      "Glob",
      "Bash(git status:*)",
      "Bash(git diff:*)",
      "Bash(git log:*)",
      "Bash(npm test:*)",
      "Bash(dotnet test:*)",
      "Bash(dotnet build:*)"
    ],
    "ask": [
      "Edit",
      "Write",
      "Bash(git commit:*)",
      "Bash(git add:*)",
      "Bash(npm install:*)"
    ],
    "deny": [
      "Bash(rm -rf:*)",
      "Bash(git push --force:*)",
      "Bash(git push -f:*)",
      "Bash(npm publish:*)",
      "Bash(curl:*)",
      "Bash(wget:*)"
    ]
  }
}
```

The exact JSON schema varies across tool versions — check your tool's docs. The principle stays stable: three buckets, pattern-based rules, project-scope configuration.

---

## Pattern syntax

Tools that take arguments (Bash in particular) are where most permission work happens. Pattern syntax generally looks like:

- `ToolName` — matches any invocation of the tool.
- `Bash(<command prefix>)` — matches Bash calls whose command starts with `<command prefix>`.
- `Bash(<prefix>:*)` — same as above, but the `:*` is explicit about "and arguments after the prefix." Many tools treat these equivalently.
- `mcp__<server>__<tool>` — pattern for MCP-provided tools (covered next session).

A few practical patterns:

- `Bash(git diff:*)` — any `git diff` invocation.
- `Bash(git commit:*)` — any `git commit` invocation. Often goes in `ask` so you can sanity-check commit messages.
- `Bash(git push:*)` — ask for normal push; deny the `--force` variant separately (see below).

The gotcha: patterns are matched top-down by most implementations, and the **most specific match wins**, but defaults and precedence vary. Read your tool's docs. When in doubt, test.

---

## Deny-first for destructive operations

A common mistake: putting `Bash(git push:*)` in `allow` because "pushing is fine." The agent then decides to recover from a conflict by running `git push --force` — and the deny rule for `--force` isn't reached because `git push:*` already matched.

The fix: **deny the specific destructive form before allowing the general form**. Some tools honor explicit deny regardless of allow ordering; others don't. The safe pattern:

```json
{
  "permissions": {
    "deny": [
      "Bash(git push --force:*)",
      "Bash(git push -f:*)",
      "Bash(git push --force-with-lease:*)",
      "Bash(git reset --hard:*)"
    ],
    "ask": [
      "Bash(git push:*)",
      "Bash(git reset:*)"
    ]
  }
}
```

Deny before ask. Deny before allow. Make the denied list *specific* so it can't be accidentally bypassed by a variant spelling.

---

## Scope

Permissions layer across the same scopes as other settings:

- **User scope** (`~/.claude/settings.json`) — personal defaults across all your projects.
- **Project scope** (`.claude/settings.json`) — team rules for this repo. Committed.
- **Local scope** (`.claude/settings.local.json`) — per-developer overrides. Gitignored.

The usual merge rule: more specific wins, project denies are respected even when user scope allows. Check your tool's precedence; it affects how you distribute permissions at team scale.

For team guardrails — "no one on this repo should ever `npm publish` unattended" — project scope is the only correct answer. Personal scope protects only you.

---

## Permissions on Custom Agents

Custom Agents (previous pre-read) have their *own* tool scoping via the `tools:` frontmatter. That scoping is separate from the project permissions. The effective permission is the intersection:

- The main agent's permissions from `settings.json`.
- The Custom Agent's tool allowlist from its frontmatter.

If either excludes a tool, the Custom Agent can't use it. This is the right model: a review agent might have `tools: [Read, Grep]` in its frontmatter *and* be running in a project where `Edit` is in `ask` — it still can't edit, because its own frontmatter excludes it.

Use the two layers deliberately. Project permissions are the team-wide floor; Custom Agent tool lists tighten further for specific roles.

---

## The "allow all" anti-pattern

The most common failure: frustrated developer, interrupted flow, "approve all future tool calls." For 20 minutes it feels productive. Then the agent decides the fastest way to resolve a merge conflict is a force push, or the fastest way to clear disk space is `rm -rf node_modules ../` with an off-by-one path.

The cost of a permission prompt is seconds per day. The cost of one destructive accident is hours to days. Even solo, keep ask/deny intact.

If the prompts are too noisy, the fix isn't "allow all" — it's tightening your allow list for the specific commands you run often. `Bash(npm test:*)` in allow means you never see a prompt for your test runs. That's the right optimization.

---

## Permissions vs Hooks

Two guardrail layers, not one. Use both:

- **Permissions** decide *which tool calls can happen*. Fast, declarative, tool-level.
- **Hooks** decide *what else happens when a tool call runs*. Arbitrary shell logic, can inspect arguments and state.

Example: `Bash(git commit:*)` is in `ask` (permission gate). The `PreToolUse` Hook on Bash runs `block-secrets.sh` (additional check). The permission asks; even if you approve, the Hook can still block the commit if the diff has a secret.

Use permissions as the first line. Use Hooks for checks permissions can't express (content inspection, state checks, external services).

---

## Common mistakes

- **Allow-list by tool name only.** `Bash` allowed blanket is effectively "allow all shell." Narrow with prefixes.
- **Ask lists that are too broad.** Every file edit asks? You'll "approve all" in five minutes. Narrow what's safe to allow.
- **Denies that aren't specific enough.** `git push:*` denied breaks your whole workflow. Deny `--force` variants only.
- **Personal-scope denies for team rules.** Teammates don't inherit them. Team rules → project scope.
- **No review of permissions over time.** New tools get added; old patterns rot. Review quarterly.

---

## Key Takeaways

- Permissions are the gate between the agent and the world: three buckets (allow / ask / deny), pattern-based, scoped across user / project / local settings. Project-scope is the team's floor.
- Least privilege is the default. Allow narrow safe patterns (`Bash(npm test:*)`, `Read`, `git status`); ask for writes and commits; deny destructive forms (`rm -rf`, `git push --force`, `npm publish`). Deny specific variants *before* allowing general forms.
- Permissions and Hooks are two layers, not one. Permissions decide whether a tool call happens; Hooks inspect and can block during the call. Use both; "allow all" is never the fix for prompt fatigue — tighter allow patterns are.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code permissions** — allow/ask/deny semantics and pattern syntax · https://docs.anthropic.com/en/docs/claude-code/permissions `[verify URL]`
- **Anthropic — Claude Code settings** — permissions live in `settings.json` · https://docs.anthropic.com/en/docs/claude-code/settings `[verify URL]`
- **NIST SP 800-53 AC-6 (Least Privilege)** — canonical framing for least-privilege as a principle · https://csrc.nist.gov/projects/risk-management/sp800-53-controls

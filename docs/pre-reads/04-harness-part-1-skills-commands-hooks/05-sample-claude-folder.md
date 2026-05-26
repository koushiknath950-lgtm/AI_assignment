# Sample `.claude/` Folder from a Reference Project
<!-- session: 04-harness-part-1-skills-commands-hooks · estimated read: ~5 min -->

**What this covers:** A realistic `.claude/` folder from the DevLog reference project, with commentary on what each file does and why it's in project scope.

---

## The layout

```
.claude/
├── skills/
│   └── write-migration/
│       └── SKILL.md
├── commands/
│   ├── new-entry.md
│   ├── review-diff.md
│   └── run-tests.md
├── hooks/
│   └── block-secrets.sh
├── settings.json
├── settings.local.json          # (gitignored)
└── README.md
```

Everything listed above is committed except `settings.local.json`, which is listed in `.gitignore` for per-developer overrides. The folder lives at the repo root alongside `AGENT.md`.

---

## `skills/write-migration/SKILL.md`

The team's migration playbook. The agent loads this whenever the user asks to add, update, or scaffold a database migration.

```markdown
---
name: write-migration
description: >
  Use when the user asks to write, create, or scaffold a database migration,
  or when the task involves adding/removing/modifying a column, table, index,
  or foreign key. Produces an EF Core migration named per our convention,
  with both Up and Down methods, registered in the Infrastructure project.
---

# Write Migration

## When this applies
- User asks to "add a migration", "update the schema", or introduces a new entity.
- Task involves schema changes: column, table, index, FK, constraint.

## Steps
1. Confirm the entity and change with the user. Don't guess.
2. Run: `dotnet ef migrations add <PascalCaseName> --project src/Infrastructure`.
3. Open the generated migration file. Verify:
   - Both `Up` and `Down` are complete.
   - The snapshot file is updated.
   - File name follows `<yyyyMMddHHmmss>_<PascalCaseName>.cs`.
4. Add a one-line `//` comment at the top of the migration stating why.
5. Do NOT apply the migration. Leave that to the developer via `dotnet ef database update`.

## Output shape
Return a unified diff against `src/Infrastructure/Database/Migrations/` only.
```

Commentary: the `description` names the verbs ("add, write, scaffold") and the domain terms ("column, table, index, FK"). The body has a short "when this applies" so the agent stays on task after it loads. Output shape is explicit — a diff, not prose.

---

## `commands/new-entry.md`

A keystroke-sized Command for creating a DevLog entry. Used several times a day.

```markdown
---
description: Scaffold a new DevLog entry with today's date and empty tags.
---

Create a new file at `content/entries/$(date +%Y-%m-%d)-untitled.md` with:

```
---
date: YYYY-MM-DD
tags: []
---

# 

```

Use today's date for YYYY-MM-DD. Leave the title blank. Open the file for editing.
```

Commentary: short, deterministic, developer-triggered. No ambiguity. The Command doesn't try to infer tags — that's the tag-inference prompt's job (Session 02).

---

## `commands/review-diff.md`

Uses the team's review rubric. A Command, not a Skill, because the developer triggers it explicitly on the staged diff.

```markdown
---
description: Review the currently staged diff against our review rubric.
---

Read the output of `git diff --cached`. Review against:

1. **Correctness** — does the change do what the commit message claims?
2. **Conventions** — does it match the rules in `AGENT.md`?
3. **Tests** — is there coverage for the new behavior?
4. **Risk** — any subtle concurrency, null, or perf issue?

Return a bullet list per section. Mark severity: (blocker), (concern), (nit).
No prose preamble.
```

Commentary: short prompt, clear output shape, references `AGENT.md` instead of restating conventions.

---

## `hooks/block-secrets.sh`

A project-scope secrets blocker. Registered as a `PreToolUse` Hook on Bash calls.

```bash
#!/usr/bin/env bash
# Blocks `git commit` if the staged diff contains likely secrets.
set -euo pipefail
exec > >(tee -a .claude/logs/hooks.log) 2>&1
echo "--- $(date -Iseconds) block-secrets ---"

input=$(cat)
command=$(echo "$input" | jq -r '.tool_input.command // ""')

# Only gate commits
if ! echo "$command" | grep -qE '^git commit'; then
  exit 0
fi

# Patterns: AWS access keys, generic sk- API keys, private keys
if git diff --cached | grep -qE '(AKIA[0-9A-Z]{16}|sk-[a-zA-Z0-9]{20,}|-----BEGIN [A-Z ]+PRIVATE KEY-----)'; then
  echo "Blocked: likely secret in staged diff. Run 'git diff --cached' to inspect." >&2
  exit 1
fi

exit 0
```

Commentary: logs every invocation, echoes *why* before exiting non-zero, only gates commits (so every other Bash call is unaffected). In project scope so the guardrail protects the whole team, not just one laptop.

---

## `settings.json`

Registers the Hook and any project-wide Claude Code configuration.

```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Bash",
        "hooks": [
          { "type": "command", "command": ".claude/hooks/block-secrets.sh" }
        ]
      }
    ]
  }
}
```

Commentary: minimal. The `matcher` limits the Hook to Bash tool calls so it doesn't run on every file edit. Exact schema varies across Claude Code versions — check the docs for the version your team runs.

---

## `README.md`

The five-minute file that pays off every onboarding.

```markdown
# `.claude/` — Agent Primitives for DevLog

This folder holds the team's shared agent setup. Everything here is in
project scope, committed, and reviewed via PR.

## What's here
- `skills/write-migration/` — playbook the agent reaches for when writing
  EF Core migrations.
- `commands/new-entry.md` — `/new-entry` scaffolds a DevLog entry.
- `commands/review-diff.md` — `/review-diff` reviews staged changes.
- `commands/run-tests.md` — `/run-tests` runs the team's test suite.
- `hooks/block-secrets.sh` — pre-commit guardrail against secrets.
- `settings.json` — registers the Hook.

## Scope choices
Everything here is in project scope because every teammate benefits.
Personal preferences go in `~/.claude/`. Per-developer overrides go in
`settings.local.json` (gitignored).

## Adding to this folder
Open a PR. Treat these files as code.
```

Commentary: the README is aimed at a new teammate's first hour. It explains the folder, the scope choice, and how to contribute — not what a Skill is (that's the docs' job).

---

## Key Takeaways

- A real `.claude/` folder is small — a handful of Skills, a handful of Commands, one or two Hooks, a settings file, a README. Under 500 lines total for most teams.
- Every file earns its place: the Skill has an explicit "use when" description, the Command is short and deterministic, the Hook logs and echoes its exit decision.
- Project scope is the default; a `README.md` explaining scope choices turns the folder into onboarding for new teammates.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic Cookbook** — reference repos with `.claude/` folders you can read · https://github.com/anthropics/anthropic-cookbook
- **Claude Code quickstart** — starter project layout Anthropic publishes · https://docs.anthropic.com/en/docs/claude-code/quickstart `[verify URL]`

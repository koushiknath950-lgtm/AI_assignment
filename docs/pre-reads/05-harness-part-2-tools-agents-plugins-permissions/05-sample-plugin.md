# Sample Plugin from a Reference Project
<!-- session: 05-harness-part-2-tools-agents-plugins-permissions · estimated read: ~5 min -->

**What this covers:** A realistic Plugin — `devlog-toolkit` — laid out in full, with commentary on the manifest, the primitives inside, and the scope decisions that make it installable.

---

## The layout

```
devlog-toolkit/
├── plugin.json                     # manifest
├── README.md                       # install + usage
├── CHANGELOG.md                    # version history
├── skills/
│   └── write-migration/
│       └── SKILL.md
├── commands/
│   ├── new-entry.md
│   └── review-diff.md
├── agents/
│   ├── review.md
│   ├── test-writer.md
│   └── doc-writer.md
├── hooks/
│   └── block-secrets.sh
└── settings.json                   # hooks registration
```

Everything the Plugin ships is inside this one folder. No absolute paths. No implicit dependencies on files outside the Plugin except `AGENT.md` in the consumer's repo — and the README documents exactly which `AGENT.md` fields the Plugin expects.

---

## `plugin.json` — the manifest

```json
{
  "name": "devlog-toolkit",
  "version": "0.3.0",
  "description": "DevLog team toolkit — migration Skill, entry/review Commands, three Custom Agents (review, test-writer, doc-writer), and a pre-commit Hook for secret blocking.",
  "author": "Platform Engineering",
  "repository": "https://github.com/example/devlog-toolkit",
  "requires": {
    "claude-code": ">=1.0.0"
  },
  "contents": {
    "skills": ["write-migration"],
    "commands": ["new-entry", "review-diff"],
    "agents": ["review", "test-writer", "doc-writer"],
    "hooks": ["block-secrets"]
  },
  "requires_agent_md": [
    "tech-stack",
    "conventions",
    "don-t-do"
  ]
}
```

Commentary: the manifest is flat and scannable. The `contents` block enumerates what's inside so a teammate can skim. The `requires_agent_md` field is a convention — *not* a built-in feature of every tool — that documents which `AGENT.md` sections the Plugin's Skills assume exist. This is the kind of extension field a team adds when discipline pays off.

The exact schema varies across Claude Code versions. The shape — name, version, description, contents — is stable.

---

## `README.md` — the acceptance test

```markdown
# devlog-toolkit

Team toolkit for the DevLog app. Ships:

- **`write-migration` Skill** — EF Core migration playbook.
- **`/new-entry` Command** — scaffold a new DevLog entry.
- **`/review-diff` Command** — review staged diff against our rubric.
- **`review` Agent** — diff review (read-only).
- **`test-writer` Agent** — writes tests for a file/module.
- **`doc-writer` Agent** — writes README sections for a module.
- **`block-secrets` Hook** — pre-commit guardrail against leaked secrets.

## Install

    claude-code plugin install devlog-toolkit@0.3.0

## Prerequisites

- `AGENT.md` at the repo root with sections: `tech-stack`, `conventions`, `don-t-do`.
- Node 20+ or .NET 8+ depending on which agents you invoke.

## What each primitive does

[one paragraph per primitive]

## Permissions

The Plugin ships no permission changes. Your project's `.claude/settings.json`
permissions apply as-is.

## Version

0.3.0 — see CHANGELOG.md.
```

Commentary: a teammate can read this in 90 seconds and install. Prerequisites are explicit ("AGENT.md with these sections"). No Slack threads required. The Permissions paragraph is small but important — Plugins should not silently loosen permissions; the consumer's project owns that.

---

## `agents/review.md` — scoped tool access

```markdown
---
name: review
description: >
  Reviews a diff against AGENT.md conventions and the team's rubric. Returns
  severity-tagged findings. Read-only: cannot modify files.
tools:
  - Read
  - Grep
  - Glob
  - Bash(git diff:*)
  - Bash(git log:*)
---

# Review Agent

You are a senior engineer reviewing a diff for correctness, convention match,
test coverage, and risk. You flag issues; you do not write code.

## Inputs
- Diff (usually `git diff --cached`).
- AGENT.md at repo root.

## Rubric
1. Correctness · 2. Conventions · 3. Tests · 4. Risk

## Output
Bullets grouped by rubric section, each tagged `(blocker)`, `(concern)`, or `(nit)`.
No prose preamble.
```

Commentary: `tools:` is tight. `Bash` is allowed only for read-only git inspection. `Edit` and `Write` are not granted. The description is written like a search query so the main agent can decide when to delegate here.

---

## `agents/test-writer.md` — write access, narrow scope

```markdown
---
name: test-writer
description: >
  Given a source file or module, writes unit tests following AGENT.md test
  conventions. Creates files under tests/ only.
tools:
  - Read
  - Grep
  - Glob
  - Edit
  - Write
---

# Test-Writer Agent

You write unit tests for code the user points you at. Follow the test framework
and conventions in AGENT.md. Create new test files under tests/; do not modify
source files under src/.
```

Commentary: this agent needs `Edit` and `Write` because writing tests is its job. The system prompt enforces scope ("do not modify source files under src/"). The frontmatter gives the *capability*; the system prompt enforces the *policy*.

---

## `hooks/block-secrets.sh` and `settings.json`

```bash
#!/usr/bin/env bash
set -euo pipefail
exec > >(tee -a .claude/logs/hooks.log) 2>&1
input=$(cat)
command=$(echo "$input" | jq -r '.tool_input.command // ""')

if ! echo "$command" | grep -qE '^git commit'; then
  exit 0
fi

if git diff --cached | grep -qE '(AKIA[0-9A-Z]{16}|sk-[a-zA-Z0-9]{20,}|-----BEGIN [A-Z ]+PRIVATE KEY-----)'; then
  echo "Blocked: likely secret in staged diff" >&2
  exit 1
fi
exit 0
```

```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Bash",
        "hooks": [
          { "type": "command", "command": "${plugin_dir}/hooks/block-secrets.sh" }
        ]
      }
    ]
  }
}
```

Commentary: the Hook uses `${plugin_dir}` (or the tool's equivalent variable) to resolve its own path — no absolute paths, no dependency on the consumer's directory layout. The consumer's `settings.json` merges with the Plugin's; the Hook registers on top of whatever the consumer already has.

---

## What makes this a shippable Plugin

Five small things separate this from a `.claude/` folder that got renamed:

1. **Manifest with a version.** Consumers can pin `0.3.0`.
2. **README that assumes nothing.** No "ask Priya how to install it."
3. **Self-contained paths.** `${plugin_dir}` instead of `~/code/devlog`.
4. **Tight tool scopes per agent.** Each agent's `tools:` list is the minimum needed.
5. **Explicit prerequisites.** `AGENT.md` sections the Plugin depends on are named in the manifest and the README.

---

## Key Takeaways

- A shippable Plugin looks like a product folder: manifest, README, CHANGELOG, self-contained paths, version pinning. Not a renamed `.claude/` directory.
- Each Custom Agent inside the Plugin carries its own tight tool list in frontmatter. Read-only agents (review) have no `Edit`; write-capable agents (test-writer) scope their output folder via the system prompt.
- The README is the acceptance test. If a teammate can't install and get value in 90 seconds, the Plugin isn't ready to ship.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic Cookbook** — reference repos with Plugin-shaped layouts · https://github.com/anthropics/anthropic-cookbook
- **Claude Code quickstart** — starter project layouts · https://docs.anthropic.com/en/docs/claude-code/quickstart `[verify URL]`

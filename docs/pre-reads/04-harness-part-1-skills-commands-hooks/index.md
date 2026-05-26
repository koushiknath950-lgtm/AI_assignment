# Session 04 — Harness Primitives Part 1: Skills, Commands & Hooks · Pre-Reads
<!-- source: ../../sessions/04-harness-part-1-skills-commands-hooks.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~35 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | Skills overview and authoring format | [01-skills-overview.md](./01-skills-overview.md) | ~10 min |
| 2 | Commands overview | [02-commands-overview.md](./02-commands-overview.md) | ~5 min |
| 3 | Hooks lifecycle events and exit-code semantics | [03-hooks-lifecycle.md](./03-hooks-lifecycle.md) | ~10 min |
| 4 | Personal vs project scope conventions | [04-personal-vs-project-scope.md](./04-personal-vs-project-scope.md) | ~5 min |
| 5 | Sample `.claude/` folder from a reference project | [05-sample-claude-folder.md](./05-sample-claude-folder.md) | ~5 min |

---

## Reading Order

Read in the order listed. Files 1–3 cover the three primitives you'll author in the session — Skill, Command, Hook. Files 4–5 layer scope and a complete reference example on top. The scope file only fully clicks after you know what the three primitives are.

---

## What to Bring to the Session

- A repo you work on daily — you will author one Skill, one Command, and one Hook against it during the hands-on block.
- Claude Code installed and authenticated against that repo; be ready to commit files in a branch.
- One candidate workflow in mind: "What do I explain to a new teammate in their first week?" — that's your Skill candidate.

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads.

### Skills overview and authoring format
- **Anthropic — Claude Code Skills** — official authoring format, frontmatter, and discovery semantics · https://docs.anthropic.com/en/docs/claude-code/skills `[verify URL]`
- **Claude Code Skills repo (community examples)** — runnable skills to learn from · https://github.com/anthropics/claude-code `[verify URL]`
- **Anthropic — Prompt library** — description-field writing style translates directly to Skill descriptions · https://docs.anthropic.com/en/prompt-library/library

### Commands overview
- **Anthropic — Claude Code slash commands** — built-in and custom command authoring · https://docs.anthropic.com/en/docs/claude-code/slash-commands `[verify URL]`
- **Cursor — Custom commands** — analogous concept in Cursor · https://docs.cursor.com/features/commands `[verify URL]`

### Hooks lifecycle events and exit-code semantics
- **Anthropic — Claude Code hooks** — lifecycle events, configuration, and exit-code semantics · https://docs.anthropic.com/en/docs/claude-code/hooks `[verify URL]`
- **Anthropic — Claude Code settings.json reference** — how hooks are registered · https://docs.anthropic.com/en/docs/claude-code/settings `[verify URL]`
- **Pro Git — Customizing Git hooks** — parallel mental model for lifecycle hooks · https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks

### Personal vs project scope conventions
- **Anthropic — Claude Code memory and scope** — personal vs project file locations · https://docs.anthropic.com/en/docs/claude-code/memory
- **Anthropic — Claude Code settings hierarchy** — how user, project, and local settings merge · https://docs.anthropic.com/en/docs/claude-code/settings `[verify URL]`

### Sample `.claude/` folder from a reference project
- **Anthropic Cookbook** — reference repos with `.claude/` folders you can read · https://github.com/anthropics/anthropic-cookbook
- **Claude Code quickstart** — starter project layout Anthropic publishes · https://docs.anthropic.com/en/docs/claude-code/quickstart `[verify URL]`

# Session 03 — Context Management & Memory as Distinct Primitives · Pre-Reads
<!-- source: ../../sessions/03-context-and-memory.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~30 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | `AGENT.md` / `CLAUDE.md` / `.cursorrules` format primer | [01-agent-md-format-primer.md](./01-agent-md-format-primer.md) | ~10 min |
| 2 | Memory vs context one-pager | [02-memory-vs-context.md](./02-memory-vs-context.md) | ~5 min |
| 3 | Compaction mechanics in Claude Code | [03-compaction-mechanics.md](./03-compaction-mechanics.md) | ~10 min |
| 4 | Example `AGENT.md` from a .NET/Angular sample project | [04-example-agent-md.md](./04-example-agent-md.md) | ~5 min |

---

## Reading Order

Read in the order listed. File 2 introduces the primitive distinction the rest of the session leans on, and Files 1 and 4 are intentionally paired — the format primer first, then a real example. File 3 (compaction) stands alone if you need to triage.

---

## What to Bring to the Session

- A real project you're active on — you will author `AGENT.md` for it during the hands-on block.
- Rough notes on your stack, directory layout, test commands, and top three "don't do this" rules — the session turns these into `AGENT.md` sections.
- Claude Code installed and pointed at the repo you'll use; know which folder `AGENT.md` or `CLAUDE.md` will live in.

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads.

### `AGENT.md` / `CLAUDE.md` / `.cursorrules` format primer
- **Anthropic — Claude Code memory (CLAUDE.md)** — official docs for the project memory file · https://docs.anthropic.com/en/docs/claude-code/memory
- **agent.md specification** — cross-tool convention for project-scoped agent instructions · https://agent.md `[verify URL]`
- **Cursor — Rules for AI** — `.cursorrules` and project rules authoring reference · https://docs.cursor.com/context/rules-for-ai `[verify URL]`
- **GitHub Copilot — Repository custom instructions** — `.github/copilot-instructions.md` format · https://docs.github.com/en/copilot/customizing-copilot/adding-repository-custom-instructions-for-github-copilot `[verify URL]`

### Memory vs context one-pager
- **Anthropic — Claude Code memory** — project, user, and local memory scopes explained · https://docs.anthropic.com/en/docs/claude-code/memory
- **Anthropic — Context windows** — how context is priced and measured · https://docs.anthropic.com/en/docs/build-with-claude/context-windows

### Compaction mechanics in Claude Code
- **Anthropic — Claude Code: manage context across long sessions** — compaction, `/compact`, and auto-compact behavior · https://docs.anthropic.com/en/docs/claude-code/memory `[verify URL]`
- **Anthropic — Prompt caching** — how cached prefixes interact with long sessions · https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching
- **Anthropic — Context window best practices** — when to truncate, summarize, or restart · https://docs.anthropic.com/en/docs/build-with-claude/context-windows

### Example `AGENT.md` from a .NET/Angular sample project
- **Anthropic Cookbook — sample agent configurations** — reference `CLAUDE.md` files in runnable repos · https://github.com/anthropics/anthropic-cookbook
- **Claude Code quickstart — sample project layouts** — starter repo structure Anthropic publishes · https://docs.anthropic.com/en/docs/claude-code/quickstart `[verify URL]`

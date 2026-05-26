# Session 05 — Harness Primitives Part 2: Tools, Custom Agents, Plugins & Permissions · Pre-Reads
<!-- source: ../../sessions/05-harness-part-2-tools-agents-plugins-permissions.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~40 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | Custom Agents / sub-agents authoring guide | [01-custom-agents-authoring.md](./01-custom-agents-authoring.md) | ~10 min |
| 2 | Plugins overview and packaging format | [02-plugins-overview.md](./02-plugins-overview.md) | ~10 min |
| 3 | Permissions model and allowlist syntax | [03-permissions-and-allowlists.md](./03-permissions-and-allowlists.md) | ~10 min |
| 4 | Tool schema basics | [04-tool-schema-basics.md](./04-tool-schema-basics.md) | ~5 min |
| 5 | Sample Plugin from a reference project | [05-sample-plugin.md](./05-sample-plugin.md) | ~5 min |

---

## Reading Order

Read in the order listed. File 4 (Tool schema) is short and gives vocabulary that Files 1–3 assume. If you're pressed for time, you can read File 4 first as a 5-minute warm-up. File 5 is the concrete example that ties the other four together.

---

## What to Bring to the Session

- Your Session 4 deliverable committed — the Skill, Command, and Hook in `.claude/`. The Plugin you build this session will bundle those.
- Claude Code installed and pointed at the sandbox repo you used for Session 4.
- One workflow role in mind: "If I could delegate one slice of my work to a specialized agent tomorrow, what would it be?" — that's your first Custom Agent.

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads.

### Custom Agents / sub-agents authoring guide
- **Anthropic — Claude Code sub-agents** — official authoring format, system prompt, tool scoping · https://docs.anthropic.com/en/docs/claude-code/sub-agents `[verify URL]`
- **Anthropic — Agents and tools overview** — agent architecture at the API level · https://docs.anthropic.com/en/docs/build-with-claude/tool-use `[verify URL]`
- **Anthropic Cookbook — agent patterns** — runnable agent orchestration examples · https://github.com/anthropics/anthropic-cookbook

### Plugins overview and packaging format
- **Anthropic — Claude Code plugins** — packaging format and manifest reference · https://docs.anthropic.com/en/docs/claude-code/plugins `[verify URL]`
- **Anthropic — Claude Code extensibility overview** — how Skills/Commands/Hooks/Agents compose into a Plugin · https://docs.anthropic.com/en/docs/claude-code/overview `[verify URL]`

### Permissions model and allowlist syntax
- **Anthropic — Claude Code permissions** — allow/ask/deny semantics and pattern syntax · https://docs.anthropic.com/en/docs/claude-code/permissions `[verify URL]`
- **Anthropic — Claude Code settings** — permissions live in `settings.json` · https://docs.anthropic.com/en/docs/claude-code/settings `[verify URL]`
- **NIST SP 800-53 AC-6 (Least Privilege)** — canonical framing for least-privilege as a principle · https://csrc.nist.gov/projects/risk-management/sp800-53-controls

### Tool schema basics
- **Anthropic — Tool use (function calling)** — JSON schema contract for tools · https://docs.anthropic.com/en/docs/build-with-claude/tool-use
- **OpenAPI specification** — analogous mental model for tool contracts · https://spec.openapis.org/oas/latest.html
- **Model Context Protocol — tool specification** — MCP's tool schema (covered next session) · https://modelcontextprotocol.io/specification

### Sample Plugin from a reference project
- **Anthropic Cookbook** — reference repos with Plugin-shaped layouts · https://github.com/anthropics/anthropic-cookbook
- **Claude Code quickstart** — starter project layouts · https://docs.anthropic.com/en/docs/claude-code/quickstart `[verify URL]`

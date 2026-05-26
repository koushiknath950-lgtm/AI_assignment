# Session 08 — Agent Orchestration, Cost, Governance & Advanced Workflows · Pre-Reads
<!-- source: ../../sessions/08-orchestration-cost-advanced.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~45 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | Agent orchestration patterns (parallel / sequential / pipeline) | [01-orchestration-patterns.md](./01-orchestration-patterns.md) | ~10 min |
| 2 | Prompt caching mechanics | [02-prompt-caching-mechanics.md](./02-prompt-caching-mechanics.md) | ~10 min |
| 3 | Claude model comparison (Opus/Sonnet/Haiku) with cost table | [03-model-comparison-and-routing.md](./03-model-comparison-and-routing.md) | ~5 min |
| 4 | Worktree-isolated execution primer | [04-worktree-isolated-execution.md](./04-worktree-isolated-execution.md) | ~10 min |
| 5 | Background vs scheduled execution | [05-background-and-scheduled-execution.md](./05-background-and-scheduled-execution.md) | ~5 min |
| 6 | AI governance at the practitioner level | [06-ai-governance-practitioner.md](./06-ai-governance-practitioner.md) | ~5 min |

---

## Reading Order

Read in the order listed. File 1 gives you the shapes of orchestration; Files 2 and 3 are the cost levers; Files 4 and 5 are the execution-mode options; File 6 is the governance posture that wraps around all of them — read it last, with the others in mind. You can read Files 3 and 5 first as short warm-ups if pressed for time — they're the quickest wins.

---

## What to Bring to the Session

- Your Session 5 Custom Agents committed (`review`, `test-writer`, `doc-writer` at minimum) — the session routes them to appropriate models.
- Five real tasks from your recent work, roughly varied in difficulty — you will run the model-routing drill against them.
- Claude Code installed, and a quick sanity check that background execution works in your environment (start a long tool call and confirm you can continue working).

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads.

### Agent orchestration patterns
- **Anthropic — Agentic workflows and orchestration patterns** — canonical framing of sequential, parallel, and pipeline agents · https://www.anthropic.com/research/building-effective-agents `[verify URL]`
- **Anthropic — Claude Code sub-agents** — how sub-agents compose into orchestrated flows · https://docs.anthropic.com/en/docs/claude-code/sub-agents `[verify URL]`
- **Anthropic Cookbook — agent patterns** — runnable examples · https://github.com/anthropics/anthropic-cookbook

### Prompt caching mechanics
- **Anthropic — Prompt caching** — cache semantics, TTLs, and scope · https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching
- **Anthropic — Pricing** — cache read / cache write vs uncached pricing · https://www.anthropic.com/pricing
- **Anthropic — Context windows** — how context size interacts with caching · https://docs.anthropic.com/en/docs/build-with-claude/context-windows

### Model comparison and routing
- **Anthropic — Models overview** — capabilities of Opus, Sonnet, Haiku · https://docs.anthropic.com/en/docs/about-claude/models
- **Anthropic — Pricing** — token prices per model · https://www.anthropic.com/pricing

### Worktree-isolated execution
- **Pro Git — `git worktree`** — canonical reference on worktrees · https://git-scm.com/docs/git-worktree
- **Anthropic — Claude Code background and worktree execution** — isolation modes in Claude Code · https://docs.anthropic.com/en/docs/claude-code/background-tasks `[verify URL]`

### Background and scheduled execution
- **Anthropic — Claude Code background tasks** — how to run long tasks non-interactively · https://docs.anthropic.com/en/docs/claude-code/background-tasks `[verify URL]`
- **Cursor — background agents** — Cursor's analogous feature · https://docs.cursor.com/background-agents `[verify URL]`
- **GitHub Actions — scheduled workflows** — the standard way to run recurring jobs in CI · https://docs.github.com/en/actions/using-workflows/events-that-trigger-workflows#schedule

### AI governance (practitioner-level)
- **NIST AI Risk Management Framework (AI RMF 1.0)** — the reference framework most enterprise governance programs map to · https://www.nist.gov/itl/ai-risk-management-framework
- **OWASP Top 10 for LLM Applications** — the practitioner-accessible threat list for AI-integrated systems · https://genai.owasp.org/llm-top-10/
- **Anthropic — Usage policies** — what vendor terms allow and disallow · https://www.anthropic.com/legal/aup

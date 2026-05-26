# Session 01 — AI Engineering Foundations, Tool Landscape & Developer Responsibility · Pre-Reads
<!-- source: ../../sessions/01-foundations-responsibility.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~45 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | How LLMs tokenize and attend to context | [01-llm-tokenization-and-context.md](./01-llm-tokenization-and-context.md) | ~10 min |
| 2 | Cursor indexing and model picker | [02-cursor-indexing-and-model-picker.md](./02-cursor-indexing-and-model-picker.md) | ~10 min |
| 3 | Claude Plan mode + Opus/Sonnet/Haiku comparison | [03-claude-plan-mode-and-model-comparison.md](./03-claude-plan-mode-and-model-comparison.md) | ~10 min |
| 4 | GitHub Copilot model selection (chat vs inline) | [04-copilot-model-selection.md](./04-copilot-model-selection.md) | ~5 min |
| 5 | Hallucination taxonomy | [05-hallucination-taxonomy.md](./05-hallucination-taxonomy.md) | ~5 min |
| 6 | Client IP hygiene | [06-client-ip-hygiene.md](./06-client-ip-hygiene.md) | ~5 min |

---

## Reading Order

Read in the order listed. File 1 sets the shared vocabulary — tokens, context, harness — that the later files reuse. Files 2–4 are the three tools the session will compare side-by-side. Files 5–6 establish the verification and safety posture the rest of the course assumes.

---

## What to Bring to the Session

- Claude Code or Cursor installed and authenticated on your machine.
- A real project repo accessible from your dev environment (not a client repo for live experimentation — use a sandbox or personal repo).
- A past AI interaction where the output surprised you — good or bad — that you are willing to share in the debrief.

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads. None are required before the session.

### 01 — LLM Tokenization and Context
- **Anthropic — Context windows** — how Claude uses context and token-counting guidance · https://docs.anthropic.com/en/docs/build-with-claude/context-windows
- **Lost in the Middle (Liu et al., 2023)** — canonical paper on position-dependent attention degradation · https://arxiv.org/abs/2307.03172
- **OpenAI tiktoken** — library for inspecting tokenization · https://github.com/openai/tiktoken
- **Cursor — Context & @-symbols** — how Cursor composes context · https://docs.cursor.com/context/overview `[verify URL]`

### 02 — Cursor Indexing and Model Picker
- **Cursor Documentation — Models** — current model picker options · https://docs.cursor.com/models
- **Cursor Documentation — Context & @-symbols** — `@` symbols and retrieval behavior · https://docs.cursor.com/context/overview `[verify URL]`
- **Cursor Documentation — Rules** — `.cursor/rules/*.mdc` and legacy `.cursorrules` · https://docs.cursor.com/context/rules-for-ai `[verify URL]`
- **Cursor — Pricing & Usage** — what the model picker costs in practice · https://cursor.com/pricing

### 03 — Claude Plan Mode and Model Comparison
- **Claude Code — Plan mode** — official description of Plan mode · https://docs.anthropic.com/en/docs/claude-code/plan-mode `[verify URL]`
- **Anthropic — Models overview** — current Opus / Sonnet / Haiku capabilities and IDs · https://docs.anthropic.com/en/docs/about-claude/models
- **Anthropic — Pricing** — per-million-token rates by model · https://www.anthropic.com/pricing
- **Claude Code — Best practices** — guidance on plan vs edit · https://docs.anthropic.com/en/docs/claude-code/best-practices `[verify URL]`

### 04 — Copilot Model Selection
- **GitHub Copilot — Changing the AI model for chat** · https://docs.github.com/en/copilot/using-github-copilot/ai-models/changing-the-ai-model-for-copilot-chat `[verify URL]`
- **GitHub Copilot — Plans comparison** · https://github.com/features/copilot/plans
- **GitHub Copilot — Choosing the right AI model** · https://docs.github.com/en/copilot/using-github-copilot/ai-models/choosing-the-right-ai-model-for-your-task `[verify URL]`

### 05 — Hallucination Taxonomy
- **Anthropic — Reducing hallucinations** · https://docs.anthropic.com/en/docs/test-and-evaluate/strengthen-guardrails/reduce-hallucinations
- **A Survey on Hallucination in Large Language Models** · https://arxiv.org/abs/2311.05232
- **Simon Willison — "Hallucinations in code are the least dangerous form"** · https://simonwillison.net/2025/Mar/2/hallucinations-in-code/ `[verify URL]`

### 06 — Client IP Hygiene
- **Anthropic — Privacy policy and data use** · https://www.anthropic.com/legal/privacy
- **GitHub Copilot — Copilot Business vs Individual data handling** · https://docs.github.com/en/copilot/overview-of-github-copilot/about-github-copilot-individual `[verify URL]`
- **Cursor — Privacy Mode** · https://docs.cursor.com/settings/privacy `[verify URL]`
- **OWASP — Top 10 for LLM Applications** · https://owasp.org/www-project-top-10-for-large-language-model-applications/

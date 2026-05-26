# Session 02 — Prompt Engineering as a Discipline · Pre-Reads
<!-- source: ../../sessions/02-prompt-engineering.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~30 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | Anthropic prompt engineering overview | [01-anthropic-prompt-engineering-overview.md](./01-anthropic-prompt-engineering-overview.md) | ~10 min |
| 2 | Role / Task / Constraints / Expected-Output framing one-pager | [02-role-task-constraints-expected-output.md](./02-role-task-constraints-expected-output.md) | ~5 min |
| 3 | Sample prompt library (.NET, Angular, Node.js, React starter templates) | [03-sample-prompt-library.md](./03-sample-prompt-library.md) | ~10 min |
| 4 | Vague-prompt anti-pattern gallery | [04-vague-prompt-anti-patterns.md](./04-vague-prompt-anti-patterns.md) | ~5 min |

---

## Reading Order

Read in the order listed. File 1 sets the vocabulary; file 2 is the practitioner shorthand the session uses throughout; files 3 and 4 give you concrete patterns to recognize and rewrite during the hands-on.

---

## What to Bring to the Session

- A real feature or bug you recently used AI to implement — bring the actual prompt you used (good or bad), pasted into a text file.
- Claude.ai, Claude Code, or Cursor authenticated and ready for live exercises.
- One workflow from your stack (e.g., "generate a .NET controller from a model," "scaffold a React form from a type") you want to systematize as a reusable prompt by the end of the session.

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads.

### 1. Anthropic prompt engineering overview
- **Anthropic — Prompt engineering overview** — official prompting guide, Claude-specific but widely applicable · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview
- **Anthropic — Use XML tags to structure your prompts** — why and how to tag sections · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/use-xml-tags
- **Anthropic — Multishot (few-shot) prompting** — technique guide with examples · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/multishot-prompting
- **Anthropic — Prefill Claude's response** — formatting and guidance constraints · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/prefill-claudes-response

### 2. R/T/C/E framing
- **Anthropic — Be clear, direct, and detailed** — the core principle R/T/C/E operationalizes · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/be-clear-and-direct
- **Anthropic — Assigning roles (system prompts)** — how and when role prompting helps · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/system-prompts `[verify URL]`
- **OpenAI — Prompt engineering best practices** — the same principles from a different lineage · https://platform.openai.com/docs/guides/prompt-engineering

### 3. Sample prompt library
- **Anthropic — Prompt library** — curated example prompts across many use cases · https://docs.anthropic.com/en/prompt-library/library
- **Anthropic Cookbook — Prompting techniques** — runnable notebooks demonstrating techniques · https://github.com/anthropics/anthropic-cookbook
- **Cursor — Rules for AI** — how to attach reusable prompt guidance to a project · https://docs.cursor.com/context/rules-for-ai `[verify URL]`
- **GitHub — Awesome ChatGPT Prompts** — community prompt collection (skim for shape, not quality) · https://github.com/f/awesome-chatgpt-prompts

### 4. Vague-prompt anti-patterns
- **Anthropic — Be clear, direct, and detailed** — the principle the rewrites apply · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/be-clear-and-direct
- **Anthropic — Prompt engineering interactive tutorial** — worked examples of vague → specific · https://github.com/anthropics/prompt-eng-interactive-tutorial
- **OpenAI — Six strategies for getting better results** — parallel taxonomy of specificity strategies · https://platform.openai.com/docs/guides/prompt-engineering/six-strategies-for-getting-better-results `[verify URL]`

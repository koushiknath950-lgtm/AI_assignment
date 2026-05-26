# Cursor Indexing and Model Picker
<!-- session: 01-foundations-responsibility · estimated read: ~10 min -->

**What this covers:** How Cursor builds and uses its repo index, the differences between Ask, Edit, and Agent modes, and how to drive the model picker deliberately instead of leaving it on Auto.

---

## The repo index

Cursor differs from Claude Code and Copilot in one fundamental way: it maintains a **vector index of your repository** that persists across sessions. When you open a folder as a Cursor workspace, it chunks the files, embeds the chunks, and stores them — locally, remotely, or both depending on your configuration. Subsequent queries retrieve relevant chunks instead of forcing you to paste files.

Three practitioner facts about the index:

- **Freshness matters.** The index updates as you edit, but large pulls, branch switches, and external file changes can leave it temporarily out of sync. If a retrieval looks stale, re-index from settings.
- **Scope is configurable.** `.gitignore` and `.cursorignore` control what gets indexed. Exclude `node_modules`, build output, generated code, lockfiles, and anything you do not want surfaced.
- **Embeddings are retrieval, not reasoning.** The index finds *probably relevant* chunks by similarity. It does not understand your class hierarchy. You still pick the right files when precision matters.

For large monorepos, an overbroad index becomes the problem it was meant to solve: retrieval returns a wall of near-misses, and the model drowns in noise. Trimming what is indexed is as important as trimming what you paste.

---

## Ask, Edit, and Agent modes

Cursor exposes several interaction modes. The differences are operational, not cosmetic.

- **Ask (Chat)** — conversational, read-only by default. The model answers questions and proposes changes, but does not touch files unless you explicitly apply its suggestions. Use for exploration, code review, and "what does this do?"
- **Edit / Cmd-K** — scoped edit. You select a region or file, ask for a change, and the model edits inline. Use for small, local changes where you already know what you want.
- **Agent** — multi-step, multi-file. The model plans, reads files, writes files, runs commands (if allowed), and iterates until it reaches a stopping condition. Use for non-trivial tasks. This is the mode that most resembles Claude Code's behavior.

Cursor's Agent mode is the closest analog to Claude Code's Plan-and-Edit flow — both assume the model acts across files, both depend heavily on the quality of injected context, and both benefit from explicit instructions about scope.

---

## `@`-symbols: the retrieval override

Cursor's index is the default; `@`-symbols are the override.

- `@file` — pin a specific file into context. Cursor will not guess; it will include the file verbatim.
- `@folder` — include every file under a path (watch token cost).
- `@code` — reference a specific symbol, usually a function or class.
- `@docs` — surface documentation from a configured source.
- `@git` — include commit history, diffs, or blame information.
- `@web` — fetch pages or search results for the current query.

Rule of thumb: when precision matters, use `@`-symbols. When you genuinely do not know where the relevant code is, let the index do its job. Alternating is normal — a first-pass exploration with the index, then a targeted second pass with explicit pins.

---

## The model picker and what it chooses between

Cursor's model picker routes your chat or agent turn to one of several providers — typically Claude (Sonnet, Opus, Haiku), GPT (4o, 4.1, o-family reasoning models), and Gemini (Pro, Flash). The available options update regularly as providers release new models; check settings for the current list.

- **Auto** — Cursor picks a model for you based on heuristics about the prompt. Convenient for routine work.
- **Explicit selection** — you override Auto and force a specific model. Needed for depth tasks, cost control, or debugging reproducibility.

When to override Auto:

- **Deep reasoning over architecture or complex refactors** — force Opus-class or reasoning models (o-series, Gemini Pro with thinking).
- **High-volume routine edits** — force Haiku or GPT-4.1-mini for cost and latency.
- **Debugging a specific behavior you've seen in a model** — explicit selection lets you reproduce.
- **Team alignment** — if your team has agreed on routing rules, explicit selection enforces them.

Auto-routing is not adversarial, but it is opaque. You cannot debug what you cannot see. When the output matters, pick the model.

---

## Pricing awareness without paranoia

Model cost varies by orders of magnitude. A 20k-token chat with Opus-class models can cost ten to twenty times a Sonnet / GPT-4.1 turn, and a hundred times a Haiku / Flash turn. Auto-routing abstracts this, but the bill does not go away.

Two practical habits:

- Skim your Cursor usage dashboard monthly. Unexpected spikes usually trace back to Agent mode runs that looped without a stopping condition.
- For exploratory brainstorming, default to mid-tier. Upgrade when the answer is insufficient, not preemptively.

The "default to Opus" reflex is the single most expensive habit in this persona. The session will make you break it.

---

## Rules files and `.cursorrules`

Cursor honors a per-project rules file — legacy `.cursorrules`, or the newer `.cursor/rules/*.mdc` — injected at the top of every session. Good uses:

- Project stack facts the model cannot infer ("use NestJS controllers, not Express routers").
- Coding conventions the team enforces ("prefer `async/await` over `.then` chains").
- Safety constraints ("never modify `migrations/` without explicit instruction").
- Test and build commands the agent should run when verifying work.

Bad uses:

- Long philosophical preambles the model will bury under later context.
- Duplicating content already in `README.md`.

Rules are persistent context — budget them the same way you budget any other context.

---

## Practical setup before the session

- Open your primary work repo (or a personal sandbox) in Cursor.
- Confirm the index is built (Settings → Indexing).
- Skim what is ignored — exclude generated code if it is leaking in.
- Open the model picker and note which models are available to your account.
- Try one Agent-mode task with Auto selected, then rerun it with an explicit model to feel the difference.

The session's hands-on exercise compares the same task across Cursor, Claude Code, and Copilot. Having Cursor warm and indexed saves demo minutes.

---

## Key Takeaways

- Cursor's index is a retrieval layer — it fetches *probably relevant* chunks by similarity. When precision matters, override with `@file` / `@code`.
- Ask, Edit, and Agent modes have different blast radii — pick mode by task scope, not habit. Agent mode is the one the session leans on most.
- Auto model selection is opaque. Explicit selection is how you debug output differences, control cost, and enforce team routing rules.

---

## External References

- **Cursor Documentation — Models** — current model picker options and pricing indicators · https://docs.cursor.com/models
- **Cursor Documentation — Context & @-symbols** — reference for every `@` symbol and retrieval behavior · https://docs.cursor.com/context/overview `[verify URL]`
- **Cursor Documentation — Rules** — format and usage for `.cursor/rules/*.mdc` and legacy `.cursorrules` · https://docs.cursor.com/context/rules-for-ai `[verify URL]`
- **Cursor — Pricing & Usage** — what the model picker costs in practice · https://cursor.com/pricing

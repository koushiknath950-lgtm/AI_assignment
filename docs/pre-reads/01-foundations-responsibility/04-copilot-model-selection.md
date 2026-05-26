# GitHub Copilot Model Selection: Chat vs Inline
<!-- session: 01-foundations-responsibility · estimated read: ~5 min -->

**What this covers:** Copilot exposes two different model choices — one for chat, one for inline completions — and they matter for very different kinds of tasks. Here is how to pick deliberately.

---

## Two model surfaces, not one

GitHub Copilot runs two distinct surfaces against two distinct model decisions:

- **Inline completions** — the grey ghost-text that appears as you type. Optimized for low latency: a few hundred milliseconds or less. The model answering here is a smaller, faster variant regardless of what you pick.
- **Copilot Chat** — the side panel (and inline chat via `⌘I` / `Ctrl+I`). Optimized for reasoning over context: multi-turn, multi-file, sometimes multi-step. This is where the model picker lives.

The two surfaces behave differently because they solve different problems. Inline wants flow-state: complete the sentence you started. Chat wants deliberation: answer the question you asked.

---

## Models available in Chat

As of early 2026, Copilot Chat typically offers some combination of:

- **GPT-4o / GPT-4.1** — OpenAI's general-purpose workhorse.
- **Claude Sonnet** — Anthropic's balanced model, added as GitHub expanded beyond OpenAI.
- **o1 / o3 / reasoning models** — deeper reasoning, more latency, for complex tasks.
- **Gemini Pro** — Google's entry.

Availability varies by plan (Individual, Business, Enterprise) and by region. Check your model picker dropdown for what you personally have — it lives next to the chat input box.

---

## Why the inline model matters less

The inline model is doing a narrow task: predict the next few lines given what you just typed. Differences between inline model versions show up mostly as:

- Latency (faster is better — slow completions break flow-state).
- Rate of accepting multi-line completions (bigger models suggest bigger chunks).
- Occasional hallucinated imports or APIs (all inline models do this to some degree).

You do not get to pick the inline model beyond the presets GitHub exposes. Accept the default; focus your attention on the chat model.

---

## When to switch models in Chat

Default your chat model and switch deliberately:

- **Daily dev, code explanations, small refactors** → GPT-4o or Claude Sonnet, whichever you prefer.
- **Complex debugging or architecture questions** → a reasoning model (o-class) when available.
- **Sensitive data policies** → whichever model your org has licensed for that workspace.

Avoid switching mid-conversation — each model has different instruction-following strengths, and you lose the conversational grounding you built up.

---

## Copilot vs Cursor vs Claude Code

A useful mental placement for the session:

- **Copilot inline** is the best tool for "typing faster in this file." It does not index your repo the way Cursor does, and it does not run agent loops the way Claude Code does.
- **Copilot Chat** is competent but not distinctive. When reasoning depth matters, Cursor's Agent or Claude Code usually wins — because the harness around the model is richer.
- The right question is not "which tool is best" but "which tool is best *for this task*."

---

## Copilot Workspace and agentic modes

GitHub has rolled out Copilot Workspace and agent-style features that go beyond inline completions. Availability depends on your org's subscription and rollout schedule. When you have access:

- Workspace-style agent runs behave more like Cursor Agent or Claude Code.
- The model picker still applies, and explicit selection still matters for depth tasks.

Treat these features as analogous to Agent modes in other tools — the same rules about scoping, planning-before-editing, and verification apply.

---

## Key Takeaways

- Copilot has two model surfaces — inline (fast, minimal reasoning) and chat (picker-driven, matters for quality). Optimize the chat pick; accept the inline default.
- Switch chat models by task: daily work → GPT-4o or Sonnet; deep reasoning → o-class or other reasoning models.
- Copilot's sweet spot is inline autocomplete. For codebase-wide reasoning, expect Cursor or Claude Code to win.

---

## External References

- **GitHub Copilot — Changing the AI model for Copilot Chat** — official docs for switching chat models · https://docs.github.com/en/copilot/using-github-copilot/ai-models/changing-the-ai-model-for-copilot-chat `[verify URL]`
- **GitHub Copilot — Plans comparison** — which models are available on which plan · https://github.com/features/copilot/plans
- **GitHub Copilot — Choosing the right AI model for your task** — model selection guidance by task type · https://docs.github.com/en/copilot/using-github-copilot/ai-models/choosing-the-right-ai-model-for-your-task `[verify URL]`

# How LLMs Tokenize and Attend to Context
<!-- session: 01-foundations-responsibility · estimated read: ~10 min -->

**What this covers:** How LLMs turn your code into tokens, how attention works over long context, and why context *quality* matters more than context *size* for day-to-day coding tasks.

---

## Tokens, not words

An LLM does not read characters or words. It reads **tokens** — integer IDs drawn from a fixed vocabulary of 100k–200k subword units. The tokenizer splits text on byte-pair boundaries: common English words map to a single token, uncommon words and identifiers split into several, and punctuation usually claims its own token.

Rough calibration for code:

- 1 token ≈ 4 characters of English prose.
- 1 token ≈ 3 characters of code (shorter because of identifiers and symbols).
- A 200-line TypeScript file is roughly 2,500–3,500 tokens.
- A typical `package.json` is 400–800 tokens.
- A minified bundle or lockfile can run into the tens of thousands.

The model never "sees" your variable `userRepositoryService` as a concept. It sees a sequence of IDs — maybe `[user, Repository, Service]`, maybe `[user, Repo, sitory, Service]`, depending on the tokenizer. This matters in three practical ways:

- Renaming well-known identifiers to idiosyncratic ones makes retrieval sloppier, because the fresh token sequence has weaker associations in the model's training.
- Verbose comments and ASCII art expand token count without adding signal the model can act on.
- Binary blobs, lockfiles, and generated code balloon token count for zero reasoning value. Excluding them from context is free quality.

You can verify counts yourself. The Anthropic token counter, OpenAI's `tiktoken`, and Cursor's inline token indicator all surface approximate counts. Get a rough intuition for the files you work in most — "this component is a ~2k token file" is a useful unit.

---

## Context window size is a budget, not a target

Modern models advertise large context windows — 200k, 1M, even 2M tokens. These are **ceilings, not recommendations**. What fits is not what reasons well.

Two well-documented effects shape day-to-day behavior:

1. **Lost in the middle.** Models attend more reliably to the start and end of the context than to the middle. A critical fact buried halfway through a 200k-token dump is often ignored, even when the model theoretically "sees" it. Academic benchmarks measure this with "needle in a haystack" tests; practitioners feel it when a requirement stated on page 4 of a spec is silently dropped from the implementation.
2. **Noise degrades output.** Irrelevant context biases the model's sampling. If you paste three unrelated files hoping the model will "figure out which matters," you make every answer slightly worse. Signal-to-noise ratio is the lever, not raw length.

The productive frame: context is a **budget you spend on signal**. Every token that isn't relevant to the task is a token that could have been a relevant one. A tight 4k-token prompt with the right file usually outperforms a 40k-token prompt with that same file plus forty near-misses.

---

## Attention, briefly

Attention is how a transformer decides which tokens in the context window influence the prediction of the next token. For each new token generated, the model scores every prior token's relevance, then reads a weighted blend. You do not need the math; you need the behavioral consequences.

Three things fall out of how attention works:

- **Order matters.** The most recent instruction tends to dominate. If you restate "return JSON only" at the end of a long prompt, you reinforce it. If you buried it in paragraph two, a later example that looks prose-like can quietly override it.
- **Repetition helps.** Mentioning a constraint twice — once at the top, once near the task — reliably beats saying it once. This is why well-crafted prompts often open with a role/constraint block and close with an explicit instruction.
- **Explicit beats implicit.** "Do not modify `payments.ts`" in the prompt outperforms hoping the model infers it from the repo layout. The model will edit any file unless you tell it not to.

---

## How context arrives in your tools

Three different mechanisms, same underlying model family:

- **Cursor** maintains a vector index of your repository. When you chat, it retrieves chunks it predicts are relevant and injects them alongside your message. You can pin explicit context with `@file`, `@folder`, `@code`, or `@docs`. Index freshness depends on recent sync.
- **Claude Code CLI** does not pre-index. It reads files on demand — either files you reference with `@path`, or files it fetches through tool calls like `Read` and `Grep`. `CLAUDE.md` and `AGENT.md` act as persistent instructions loaded at session start.
- **GitHub Copilot** sees the active editor buffer, a window around your cursor, and increasingly a set of recently touched files. Chat can reference open files explicitly; inline completions work on what is directly in front of the cursor.

These differences explain why the same prompt returns different answers across tools. The model weights are the same; the context the model receives is not.

---

## What degrades context quality

A non-exhaustive list of anti-patterns practitioners hit weekly:

- **Pasting huge log files** when a 20-line stack trace slice would do.
- **Including a whole schema** when one table is the subject.
- **Attaching irrelevant tests or fixtures** because "maybe it'll help."
- **Stale `AGENT.md` / `CLAUDE.md`** contradicting current code — the model trusts your instructions over what it sees.
- **Mixed concerns in one turn** — "fix this bug, also refactor this module, also add logging."
- **Copy-pasting entire files when one function is the target** — the other 300 lines compete for attention.

A useful drill before pressing Enter: *"If a senior engineer had 60 seconds and only this context, could they do the task?"* If the answer is no because of noise, not missing info — cut.

---

## The harness determines half the output

Every tool wraps the model in a **harness**: a system prompt, a tool set, context injection rules, sampling defaults. The harness is the reason "Sonnet in Cursor" and "Sonnet in Claude Code" feel different. Same weights, different wrapper.

This is the most important takeaway going into Session 1. When an AI result surprises you, the harness is usually the variable — not the model. The session's decision tables assume you already believe this.

---

## Key Takeaways

- Context is a budget measured in tokens — spend it on signal, not coverage. Noise actively degrades output; bigger context window ≠ better output.
- The same model behaves differently in Cursor, Claude Code, and Copilot because each injects context and wraps the model differently. Switching tools changes the harness, not the weights.
- Lost-in-the-middle is real. For long prompts, restate critical constraints near the task — and be explicit about what *not* to touch.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Context windows** — how Claude uses context and token-counting guidance · https://docs.anthropic.com/en/docs/build-with-claude/context-windows
- **Lost in the Middle (Liu et al., 2023)** — canonical paper on position-dependent attention degradation · https://arxiv.org/abs/2307.03172
- **OpenAI tiktoken** — library and playground for inspecting tokenization · https://github.com/openai/tiktoken
- **Cursor — Context & @-symbols** — how Cursor composes context for chat and agent mode · https://docs.cursor.com/context/overview `[verify URL — if not found, search "Cursor docs context overview"]`

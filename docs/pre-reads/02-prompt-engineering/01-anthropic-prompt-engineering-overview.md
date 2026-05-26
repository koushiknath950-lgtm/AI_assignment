# Anthropic's Prompt Engineering Overview
<!-- session: 02-prompt-engineering · estimated read: ~10 min -->

**What this covers:** How Anthropic frames prompt engineering in its official docs — the techniques that reliably improve output, and the practitioner shorthand the session builds on top of them.

---

## What prompt engineering actually is

Anthropic treats prompt engineering as a structured discipline, not a vibe. The working definition from their docs: iteratively refining the text you send a model until outputs are reliable across cases. That framing has two implications. First, prompt engineering is empirical — you write, run, measure, refine, and save what works. Second, the unit of work is a *prompt*, not a *sentence* — a prompt is a structured artifact with multiple parts, not a chat message tossed over a wall.

Session 2 compresses Anthropic's guidance into one four-part mnemonic: **Role / Task / Constraints / Expected-Output**. Before the session, it helps to know where that mnemonic comes from and what the official docs say in more detail.

---

## The principles that move the needle

Anthropic's prompt engineering guide ranks techniques roughly by expected impact. In order:

1. **Be clear, direct, and detailed.** State the goal. State the constraints. State what "good" looks like. Most prompt failures are under-specification, not model failure.
2. **Use examples (few-shot prompting).** Show the model two or three input/output pairs. Examples are more reliable than prose for formatting.
3. **Let the model think.** For non-trivial reasoning, ask the model to reason step-by-step or use `<thinking>` tags before it commits to an answer.
4. **Use XML tags to structure prompts.** Wrap distinct sections (`<context>`, `<code>`, `<instructions>`, `<output_format>`) so the model can reliably identify what's what.
5. **Assign roles.** System prompts or opening lines that cast the model ("You are a senior .NET engineer reviewing a PR for security issues…") change the register and depth of the response.
6. **Prefill responses.** Start the model's reply with a specific token (`{`, `<diff>`, `## Summary`) to constrain format.
7. **Chain prompts.** Break a complex task into a sequence of smaller prompts where each one's output feeds the next.

Of these, the first two do the heavy lifting. The rest are multipliers.

---

## Clear, direct, and detailed

"Be detailed" is the instruction most developers resist. A common objection: "I don't want to hand-hold the model." But detail is not hand-holding — it is scoping. A detailed prompt tells the model what to include *and* what to exclude. It reduces the search space and suppresses invention.

What detail looks like in practice:

- Don't say "fix this function." Say "fix the off-by-one at the last page of this paginator."
- Don't say "write a test." Say "write an xUnit test using FluentAssertions covering the empty-input and null-input edge cases."
- Don't say "refactor for clarity." Say "extract the parsing logic into a new `RequestParser` class; keep method signatures stable; do not introduce new packages."

Each sharpening pays for itself within one iteration.

---

## Examples do more than instructions

If you want a specific output format, show the model two or three examples of that format. Few-shot prompting is consistently more reliable than describing the format in prose. Models trained on vast code corpora infer structure from pattern matching; text descriptions leave more room for interpretation.

A tactical rule: if you have iterated three times on wording and the format is still wrong, stop iterating the prose and add an example. One concrete `<example>` block usually replaces a paragraph of format instructions.

---

## Role prompting and why it helps

Telling the model *who* it is affects *how* it writes. "You are a senior Node.js engineer who writes defensive code" produces different code than "You are helpful." The role does three things at once: it sets vocabulary, it biases toward a level of rigor, and it primes the model to consider domain-specific concerns (security, performance, testing) without you listing them.

Roles don't replace constraints. They complement them. Role gets you maybe 60% of the way; stated constraints close the remaining 40%.

---

## XML tags to structure a prompt

Claude models respond especially well to XML-style tagging. The pattern:

```
<context>
[background: codebase conventions, stack, prior decisions]
</context>

<code>
[the relevant files or snippets]
</code>

<task>
[what to do]
</task>

<constraints>
- no new dependencies
- must match existing logging convention
</constraints>

<output_format>
Return a unified diff. No prose preamble.
</output_format>
```

Anthropic's docs make an explicit case for this: XML tags disambiguate sections better than headings or bullet lists, and Claude's training treats them as first-class structure. You don't need a parser — the tags are purely semantic markers in the prompt. Other models (GPT, Gemini) tolerate XML-style tagging too. The session's R/T/C/E framing is a lightweight equivalent of this structure.

---

## Letting the model think

For tasks that involve genuine reasoning — debugging a subtle issue, choosing between architectural approaches, explaining a trade-off — asking the model to think before answering improves quality. Two patterns:

- **Explicit prompt:** "Before writing code, list the three approaches you considered and explain why you chose one."
- **Thinking tags:** `<thinking>…</thinking>` blocks the model can use to reason out loud, separate from the final answer.

Anthropic's extended-thinking API exposes this as a first-class feature on newer models. Even without API-level thinking, adding "think step by step before answering" to a prompt produces measurably better reasoning.

The trade-off is latency and tokens. Don't add thinking to trivial tasks. Add it when the cost of a wrong answer exceeds the cost of the extra tokens.

---

## Prefilling the response

Prefilling means starting the model's reply with the first few tokens of the expected format. If you want JSON, prefill `{`. If you want a diff, prefill `<diff>`. If you want a bullet list, prefill `-`. The model continues from the prefill, which makes it very hard to preface the answer with "Sure, here's the JSON you asked for:" filler.

This is the single easiest technique for getting machine-parseable output from a chat model. The session won't dwell on it, but it will come up when you build the tag-inference prompt as homework — which needs to return pure structured output.

---

## Where R/T/C/E fits in

The session uses **Role / Task / Constraints / Expected-Output** as the practitioner shorthand. Mapping to Anthropic's techniques:

- **Role** = the role-prompting technique.
- **Task** = the "be clear and direct" principle applied to the action.
- **Constraints** = the "be detailed" principle — what to include and exclude.
- **Expected-Output** = prefilling + format examples + XML output tags combined.

The mnemonic is narrower than the full Anthropic guide, but it's easier to keep in your head during daily work. Session 2 trains you to hit all four without thinking. Advanced techniques (few-shot, chain-of-thought, prefilling) layer on top once the base structure is habitual.

---

## Prompts are artifacts, not chat messages

A theme running through Anthropic's guidance: the good prompt you wrote today is an asset. Save it. Version it. Template it. The session treats the prompt itself as a deliverable — your DevLog homework is to write a *tag-inference prompt* as a file in your repo, not a message you sent once.

This reframes prompt engineering. The question is not "what should I type into the chat today" but "what prompt am I going to commit to version control and reuse forever."

---

## Key Takeaways

- Prompt engineering is structured and empirical — detail, examples, and explicit structure move output quality more than clever wording.
- Anthropic's highest-leverage techniques are clarity/detail, few-shot examples, and XML tag structure; role prompting and prefilling are strong multipliers.
- The session's R/T/C/E mnemonic compresses Anthropic's guidance into four parts you can hit on every prompt without reference to docs.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Prompt engineering overview** — official prompting guide, Claude-specific but widely applicable · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview
- **Anthropic — Use XML tags to structure your prompts** — why and how to tag sections · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/use-xml-tags
- **Anthropic — Multishot (few-shot) prompting** — technique guide with examples · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/multishot-prompting
- **Anthropic — Prefill Claude's response** — formatting and guidance constraints · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/prefill-claudes-response

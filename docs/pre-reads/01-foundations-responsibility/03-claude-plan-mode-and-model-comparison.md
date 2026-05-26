# Claude Plan Mode and Opus / Sonnet / Haiku Comparison
<!-- session: 01-foundations-responsibility · estimated read: ~10 min -->

**What this covers:** What Plan mode does in Claude Code, when it pays off versus Edit mode, and how Opus, Sonnet, and Haiku differ on reasoning depth, speed, and cost — so you can stop defaulting to the biggest model.

---

## Plan mode, literally

Plan mode is Claude Code's "propose before acting" flow. You toggle into Plan mode, describe the task, and the model produces a structured plan — files to touch, changes per file, order of operations, open questions. **No edits happen until you approve the plan.** When you approve, the model either executes the plan itself or you exit Plan mode and run Edit-mode turns against it.

The split matters because the default alternative — Edit mode — lets the model write code the moment it decides it knows enough. For a well-scoped task, that is fine. For ambiguous, multi-file, or destructive work, it is how five files change when you expected two.

What a good plan looks like:

- A numbered list of concrete steps, each touching a specific file or function.
- Stated assumptions ("assuming the existing `UserService` contract is stable").
- Open questions the model wants clarified before writing code.
- An order that makes interim states buildable where possible.

What a bad plan looks like:

- "I'll refactor the module to be cleaner."
- Missing files the task clearly implies (e.g., touches the controller but not the DTO).
- Hallucinated APIs named in step descriptions — a surprisingly good early signal. See the hallucination pre-read.

When the plan looks wrong, the fix is to correct the plan, not the code. Two minutes on planning saves twenty on revert-and-retry.

---

## When to use Plan mode vs Edit mode

A working heuristic for daily use:

**Use Plan mode when:**

- The change spans multiple files or modules.
- The requirement is ambiguous or has multiple valid interpretations.
- The change is destructive or hard to reverse (deletes, schema migrations, config rewrites).
- You are working in unfamiliar code and want the model to expose its assumptions.
- You are about to run an agent unattended and want a sanity-check before stepping away.

**Use Edit mode when:**

- The scope is one file or one function.
- The change is clearly reversible (small feature, test tweak, rename).
- You already know what you want and just need typing acceleration.
- You are in a tight iteration loop — plan-edit-test-repeat at small scale.

The mentor's rule for Session 1: **"Plan mode is a code review *before* the code exists."** Treat it that way.

---

## Approving plans well

Plan mode only helps if you actually engage with the plan. Common approval failures:

- **Rubber-stamping** — clicking approve without reading, because the plan "looks reasonable." Plans that look reasonable can still invent APIs.
- **Approving around a known gap** — the plan skips error handling and you think "I'll add it after." You will not.
- **Approving plans for wrong scope** — the plan touches files outside the requested module because the model extrapolated. Tighten the scope and re-plan.

A useful rule: if you do not understand a step, ask the model to explain it *before* approving. The cost is a minute. The benefit is catching invention while it is still cheap to fix.

---

## Opus, Sonnet, Haiku — the practical map

Claude's current model tier is three named models, refreshed periodically:

- **Opus** — deepest reasoning. Handles long-horizon tasks, tricky refactors, architecture questions, ambiguous specs. Slower and more expensive per token. Best when the value of a correct answer vastly exceeds latency cost.
- **Sonnet** — the workhorse. Balanced reasoning, speed, and cost. Default for daily development, code generation, and most agent work. Most teams route 70%+ of volume here.
- **Haiku** — fast and cheap. Best for well-defined edits, lint-style fixes, bulk transformations, classification, and high-frequency automations. You should notice the latency difference immediately.

Model families version — as of early 2026, Claude 4.7 Opus is current; Sonnet and Haiku track the same family generation. When you read docs, pay attention to the model ID, not just the name.

---

## A decision table you can actually use

| Task | Model | Reasoning |
|------|-------|-----------|
| Rename a variable across a file | Haiku | Trivial, well-scoped, fast feedback |
| Write a typical feature against a clear spec | Sonnet | Bread-and-butter daily work |
| Debug a subtle bug across 3 modules | Opus | Ambiguous cause, multi-file reasoning |
| Draft a Plan for a multi-file refactor | Sonnet | Plan drafting itself is not the deepest sub-task |
| Execute an approved plan step-by-step | Sonnet or Haiku | Reasoning already absorbed by the plan |
| Review a PR for subtle logic bugs | Opus | Catch what tests miss |
| Generate 50 near-identical boilerplate files | Haiku | Volume, low variance |
| Brainstorm architecture options | Opus | Depth pays off |
| Run a background sub-agent doing grep + summarize | Haiku | Cheap and parallelizable |

The core anti-pattern Session 1 attacks: **defaulting to Opus "to be safe."** Opus is not safer — it is more expensive, slower, and often produces the same answer on well-scoped tasks. Match the tool to the task.

---

## Cost intuition

Order-of-magnitude pricing (verify current rates on Anthropic's pricing page):

- Haiku is typically 5–10× cheaper than Sonnet per token.
- Sonnet is typically ~5× cheaper than Opus per token.
- So Haiku is roughly 25–50× cheaper than Opus. For a 50k-token agent session, this is the difference between dollars and cents.

At an individual scale, the cost differences are invisible. At team scale — thirty developers running agent mode daily — they add up to real line items. The session's routing-table deliverable exists for this reason.

---

## Plan mode and model selection are orthogonal

You can:

- Plan with Sonnet (cheap), execute with Sonnet (familiar).
- Plan with Opus (depth) for a thorny refactor, execute with Sonnet (speed).
- Plan with Sonnet, then execute individual steps with Haiku if the steps are mechanical.

The common mistake is to pick one model for the whole task up front. Split the task, pick the model per phase.

---

## What a plan artifact looks like in practice

A Plan mode output you can act on usually has three blocks:

1. **Intent** — one paragraph restating the goal in the model's own words.
2. **Steps** — numbered, file-scoped, each small enough to be obviously correct.
3. **Open questions** — things the model chose not to decide unilaterally.

Save the plan text alongside your PR if the change is non-trivial. Future you — or the reviewer — benefits from seeing the reasoning, not just the diff.

---

## Key Takeaways

- Plan mode turns AI work into "propose-then-approve." Use it for ambiguous, multi-file, or destructive changes; use Edit mode for well-scoped local edits.
- Opus / Sonnet / Haiku map to reasoning depth / daily workhorse / fast-cheap. Default to Sonnet, promote to Opus for ambiguity, demote to Haiku for mechanical work.
- Plan and execute with different models when the task splits cleanly. The model you pick for drafting the plan does not have to be the one that executes it.

---

## External References

- **Claude Code — Plan mode** — official description of Plan mode and approval UX · https://docs.anthropic.com/en/docs/claude-code/plan-mode `[verify URL — if not found, search "Claude Code plan mode"]`
- **Anthropic — Models overview** — current Opus / Sonnet / Haiku capabilities and IDs · https://docs.anthropic.com/en/docs/about-claude/models
- **Anthropic — Pricing** — per-million-token rates by model · https://www.anthropic.com/pricing
- **Claude Code — Best practices** — guidance on when to plan, when to edit · https://docs.anthropic.com/en/docs/claude-code/best-practices `[verify URL]`

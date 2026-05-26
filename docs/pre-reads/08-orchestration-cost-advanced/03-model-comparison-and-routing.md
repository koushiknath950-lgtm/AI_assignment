# Claude Model Comparison with Cost Table
<!-- session: 08-orchestration-cost-advanced · estimated read: ~5 min -->

**What this covers:** A compact comparison of Claude's model tiers (Opus / Sonnet / Haiku), the tasks each fits, and a routing table you can paste into your team docs.

---

## The three tiers

Claude models sit in three capability tiers, deliberately priced and sized for different work:

- **Haiku** — fast and cheap. Best for high-volume, simple tasks: classification, tagging, summarization of short inputs, routing decisions.
- **Sonnet** — the daily driver. Best for coding, review, refactoring, Q&A, moderate reasoning. This is most of your work.
- **Opus** — deep reasoning. Best for ambiguous debugging, architecture decisions, multi-file reasoning with subtle interactions. Slowest and most expensive.

The jump from Haiku to Sonnet is big in capability; the jump from Sonnet to Opus is more specialized — Opus shines on genuinely hard reasoning, but for routine code it's often indistinguishable from Sonnet at a significantly higher price.

---

## Rough cost picture

Token prices change; check `https://www.anthropic.com/pricing` for current numbers. But the *ratios* are durable and are what you should internalize:

| Model | Relative input cost | Relative output cost | Relative speed |
|---|---|---|---|
| Haiku | ~1x (cheapest) | ~1x | Fastest |
| Sonnet | ~10-15x Haiku | ~10-15x Haiku | Medium |
| Opus | ~40-60x Haiku | ~40-60x Haiku | Slowest |

(Exact multiples shift; the pattern "Haiku << Sonnet << Opus by an order of magnitude each" is stable.)

The practical upshot: running an Opus query for something Haiku would handle is roughly a 40-60x markup. If 30% of your prompts could drop from Opus to Sonnet without quality loss, you cut your bill by nearly 30%. If 30% more could drop from Sonnet to Haiku, another big chunk goes.

---

## The routing table

A useful starting point for your team docs. Adjust based on your own experience.

| Task type | Route to | Why |
|---|---|---|
| Tag inference / short classification | Haiku | Simple pattern-match task; Sonnet is overkill |
| Summarizing a short doc or diff | Haiku | Fast, cheap, good enough for summaries of known-shape inputs |
| Routing / "which agent should handle this?" | Haiku | Decision logic benefits from speed; quality ceiling is fine |
| Everyday coding task with clear spec | Sonnet | The default |
| Code review against a rubric | Sonnet | Good judgment, handles conventions; Opus rarely differentiates |
| Small refactor with clear scope | Sonnet | Structural work; Sonnet handles it well |
| Answering "how does this codebase work?" | Sonnet | Codebase Q&A; Sonnet's reasoning is sufficient |
| Writing a spec from a rough ticket | Sonnet | Structured output, clear input |
| Ambiguous multi-file debugging | Opus | Where deep reasoning across files pays |
| Architecture or design decision | Opus | Trade-off analysis benefits from Opus's depth |
| "I've tried three approaches; none work" | Opus | Escalate after Sonnet has struggled |
| One-off creative prompts (brainstorming) | Sonnet | Opus is rarely meaningfully better |

The routing should be revisited quarterly. New model versions shift the table — sometimes Sonnet picks up capability that previously forced Opus; sometimes Haiku picks up capability that let you drop Sonnet.

---

## The escalation rule

A useful pattern: **start cheap, escalate on failure**. Run the task on Sonnet. If the output is wrong or the model says "I can't reason about this confidently," escalate to Opus with the same prompt. Don't start at Opus by default.

In practice:

- Default route: Sonnet.
- Volume / trivial routes: Haiku (tagging, classification).
- Escalation route: Opus (only after Sonnet has been tried).

This discipline catches the "always use the biggest" anti-pattern without sacrificing quality on the hard cases.

---

## When Haiku wins and when it doesn't

Haiku is strong at:

- Tasks with a clear, small output shape (a label, a summary paragraph, a JSON record).
- Pattern-matching over short inputs.
- High-volume calls where latency per call matters.

Haiku struggles with:

- Multi-step reasoning that requires keeping many facts in mind.
- Nuanced code review where subtle issues matter.
- Long context where attention drift hurts more than it helps.

If you're using Haiku and the output quality is unreliable, check whether the task is in Haiku's sweet spot. Often the fix isn't "bigger model" — it's a tighter prompt or a narrower input.

---

## Composing with orchestration

The model-routing table composes with Session 5's Custom Agents. Each agent role picks the model that fits its role:

- Research agent → Haiku or Sonnet (read-only, pattern matching).
- Implementation agent → Sonnet (the bulk of coding work).
- Review agent → Sonnet (judgment, rubric matching).
- Deep-reasoning agent (escalation only) → Opus.

Commit the per-agent model choice in the agent's frontmatter or config. Make it visible. When someone questions "why is our token bill high?" the routing is in code, not folklore.

---

## Cross-tool portability

The routing discipline is tool-agnostic. Cursor has model pickers; GitHub Copilot has model choice; Gemini CLI has model selection. The map changes (different model names, different pricing) but the principle holds: there is a cheap tier, a default tier, and a specialist tier. Route per task, not per tool preference.

---

## Common mistakes

- **Defaulting to Opus for everything.** The single most expensive habit. Most work fits Sonnet.
- **Never trying Haiku.** Haiku handles a real share of real work; skipping it entirely is leaving money on the table.
- **Not revisiting routing after model updates.** New versions shift the table. A quarterly review pays for itself.
- **Hiding the model choice.** If the per-agent model isn't visible in code, no one reviews it.

---

## Key Takeaways

- Claude has three tiers: **Haiku** (cheap, fast, for classification / summarization / routing), **Sonnet** (the default for coding / review / Q&A), **Opus** (specialist for deep reasoning and ambiguous debugging). Each tier is roughly an order-of-magnitude jump in cost.
- Default route: Sonnet. Volume routes: Haiku. Escalation route: Opus (only after Sonnet has been tried). Route per task type, not per developer preference — commit the routing decision in code.
- Revisit the routing table quarterly. New model versions shift the capability boundaries; what needed Opus last year may fit Sonnet this year.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Models overview** — capabilities of Opus, Sonnet, Haiku · https://docs.anthropic.com/en/docs/about-claude/models
- **Anthropic — Pricing** — token prices per model · https://www.anthropic.com/pricing

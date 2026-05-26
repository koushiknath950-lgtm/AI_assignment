# OpenSpec and BMAD: Conceptual Overviews
<!-- session: 06-spec-driven-development · estimated read: ~10 min -->

**What this covers:** Two adjacent spec frameworks — OpenSpec and BMAD — what they are, where they differ from Spec-kit, and when a team would choose one over the others. Not a tutorial. A landscape map so you can tell which tool fits which context.

---

## Why even learn about these

Spec-kit is the daily driver for this curriculum — lightweight, artifact-first, fits a ticket-sized unit of work. But Spec-kit isn't the only spec framework, and it isn't always the right fit. Larger teams, regulated industries, and broader methodology needs push toward heavier tools.

Knowing the landscape serves two purposes: you can explain to your team why you picked Spec-kit, and you can spot the day when your project outgrows Spec-kit and needs something else.

---

## OpenSpec — the formal end of the spectrum

OpenSpec (the methodology, not a specific tool) is a more formal spec framework oriented around the full feature lifecycle. Where Spec-kit is designed to fit a single ticket on a Tuesday morning, OpenSpec is designed to fit a quarter-long feature across a team of fifteen.

### What distinguishes OpenSpec

- **Broader lifecycle.** Specs cover the feature from initial intent through release and post-release review. There are explicit stages: draft, review, approve, implement, validate, archive.
- **Heavier structure.** More sections, more formal requirements language ("MUST," "SHALL," "SHOULD" in the RFC 2119 sense), more explicit traceability from requirement to test case.
- **Review cadence.** Specs go through formal review gates, not just a single PR review.
- **Traceability.** Acceptance criteria link to test cases. Test cases link to implementation. Changes link to spec versions.

### When OpenSpec fits

- Large teams (>10 engineers) working on a shared feature.
- Regulated contexts — healthcare, finance, government — where audit trails matter.
- Long-lived features where the spec is a living document across quarters.
- Cross-team dependencies where the spec is the contract between teams.

### When it doesn't

- Single-ticket work. OpenSpec's structure is overhead if you're going to merge in a week.
- Small teams where the review cadence slows you more than it helps.
- Exploratory work where the requirements aren't stable yet.

The core trade: OpenSpec's formality is insurance. You pay premium (more ceremony, more artifact) in exchange for protection against downstream disputes and audit gaps. If you don't need the insurance, don't pay the premium.

---

## BMAD — the broader methodology

BMAD stands for **Business → Model → Architecture → Development**. Unlike Spec-kit and OpenSpec, BMAD isn't primarily a spec tool — it's a full methodology where specs are one artifact among several. It prescribes how you move from business intent through model, architecture, and finally code.

### What distinguishes BMAD

- **Upstream coverage.** BMAD starts at business intent and stakeholder analysis. Spec-kit starts at a ticket.
- **Layered artifacts.** A Business layer produces business requirements. Those feed Model (domain modeling). Model feeds Architecture (system design). Architecture feeds Development (specs + code).
- **Agent roles per layer.** BMAD typically uses multiple specialized agents — a business analyst agent, a model agent, an architect agent — that pass artifacts down the chain.
- **Methodology, not tool.** BMAD is adopted as a way of working, with implementations varying (some are tool-specific, some are conceptual).

### When BMAD fits

- Greenfield projects where the upstream analysis hasn't happened.
- Teams that want AI-assisted business and design work, not just AI-assisted implementation.
- Organizations adopting "AI-native" product development end-to-end.
- Projects where the gap between business intent and code is wide — non-trivial domain modeling, multi-system architecture.

### When it doesn't

- Iterating on an existing codebase where business intent and architecture are settled.
- Small bug fixes and feature adds — BMAD's upstream layers add ceremony for no gain.
- Teams that already have strong product management and architecture practices; BMAD may duplicate what humans are already doing.

The core trade: BMAD is the most ambitious of the three. It asks you to restructure how your whole team works, not just how specs get written. The payoff is significant when it fits; the cost is significant when it doesn't.

---

## Quick comparison

| Dimension | Spec-kit | OpenSpec | BMAD |
|---|---|---|---|
| **Scope** | Single feature / ticket | Feature across lifecycle | End-to-end methodology |
| **Weight** | Light | Medium-heavy | Heavy |
| **Artifacts per feature** | 3 (spec, plan, tasks) | 5+ (spec, review log, test mapping, validation, archive) | Many (per layer: business → model → architecture → dev) |
| **Team size fit** | 1–10 | 10–50 | 10–100+ |
| **Best for** | Daily engineering work | Regulated / long-lived features | Greenfield, AI-native product dev |
| **Typical cadence** | One per ticket | One per feature over weeks/months | Continuous across layers |

This table over-simplifies on purpose. The real decision isn't "which framework" — it's "which artifacts do I actually need for this work?"

---

## The thing all three share

Despite the different weights and scopes, all three frameworks share one insight: **spec first, implement against spec, review against spec**. Whatever framework you pick, the discipline is the same — the contract exists before the code, and the review checks the code against the contract.

If you internalize that discipline, switching frameworks later is a matter of adjusting the artifact shape and ceremony, not re-learning the idea.

---

## Picking for a team

Three questions to choose:

1. **How long does the feature live?** Weeks → Spec-kit. Months → OpenSpec. Program of work → BMAD.
2. **How regulated is the context?** Audit trails required → OpenSpec. Not particularly → Spec-kit.
3. **How much upstream work does the feature need?** Business intent and architecture settled → Spec-kit / OpenSpec. Needs end-to-end re-think → BMAD.

The trap to avoid: shopping for frameworks. Pick one, use it on three or four features, then evaluate. Switching frameworks every month because the current one "doesn't feel right" is its own anti-pattern.

For this curriculum and for most app-dev work in an IT services context, Spec-kit is the default. Keep OpenSpec and BMAD in the back pocket for when a client engagement or a team scale-up makes them fit.

---

## Common mistakes

- **Treating frameworks as religious choices.** They aren't. Pick one for context, switch when context shifts.
- **Adopting the heaviest framework first.** Teams that start with OpenSpec often abandon specs entirely when the ceremony burns out the team. Start light, add rigor as you need it.
- **Ignoring the frameworks entirely.** "We don't need a spec framework, we have good PMs" — maybe. But the agent still needs a contract. Pick one.

---

## Key Takeaways

- Spec-kit (light, ticket-sized), OpenSpec (formal, lifecycle-wide), and BMAD (broad methodology, end-to-end) solve different scales of problem. They share the core insight: spec first, implement against spec, review against spec.
- Pick by context — team size, regulatory needs, lifecycle of the feature. For app-dev engineers in an IT services setting, Spec-kit is the daily driver; reach for the others only when scale or regulation requires it.
- Frameworks are not religious choices. Start with Spec-kit, use it for a quarter, evaluate. Switching every month is an anti-pattern; ignoring specs entirely is a worse one.

---

## External References

> These links are supplementary — not required reading before the session.

- **OpenSpec — project site** — canonical overview of the OpenSpec methodology · https://openspec.org `[verify URL]`
- **BMAD Method — repository** — Business → Model → Architecture → Development framework · https://github.com/bmadcode/BMAD-METHOD `[verify URL]`
- **Anthropic — Building Claude-native workflows** — context for why multiple spec frameworks exist · https://docs.anthropic.com/en/docs/claude-code/overview `[verify URL]`

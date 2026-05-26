# Spec-Ready Checklist Template
<!-- session: 06-spec-driven-development · estimated read: ~5 min -->

**What this covers:** The gate that decides *whether* a ticket is worth a spec, a ready-to-use checklist you can paste into any spec, and the rule-of-three for ambiguous cases.

---

## Why a gate matters

Teams that spec *every* ticket burn out and abandon specs within a month. Teams that spec *nothing* drift — the agent invents details, code diverges from intent, reviews devolve into taste debates.

The fix is a gate: a short checklist you run before writing a spec. If enough boxes check, write the spec. If not, skip it and go straight to implementation. The gate is deliberately imperfect — a little over-specification and a little under-specification are both fine. The goal is "most of the time, the right call."

---

## The gate questions

Four questions. Each has a yes/no answer. If three of four are *yes*, write the spec.

### 1. Will this change touch more than one file, or more than one module?

Yes means coordinated work. The agent needs to know which files to touch, in what order, with what compatibility guarantees. A spec surfaces those decisions; a prompt usually misses them.

No means a localized edit. A rename, a one-line fix, an in-place refactor. No spec needed — the prompt can carry the full context.

### 2. Is this new behavior, or is it a refactor / cleanup?

New behavior means there's *something to specify* — what it does, what it doesn't, how it succeeds. Refactors have no new behavior by definition; their spec would say "same behavior as before."

Rename-a-method, extract-a-class, move-to-folder — no spec. Add-a-new-endpoint, introduce-a-new-flow, support-a-new-input — spec.

### 3. Is there ambiguity that would benefit from a written decision?

"Users need to export entries" has ambiguity: what format, what scope, what date range, what happens on errors. Writing the spec forces those decisions before implementation.

"Fix the off-by-one in the paginator" has no ambiguity — the bug is the spec. No document needed.

### 4. Do I have (or can I write) 3+ testable acceptance criteria?

This is the forcing function. If you can't write 3 acceptance criteria that would be assertions in a test, you don't have enough clarity to write a spec. Either do more upstream thinking first, or drop the spec and work in exploratory mode.

The inverse: if you *can* write 3+ testable criteria easily, you have enough signal that a spec will be useful.

---

## The rule-of-three

Count the yeses:

- **4 yes** → definitely write a spec.
- **3 yes** → write a spec. The fourth question is the weakest signal; three out of four is enough.
- **2 yes** → judgment call. Default to *not* writing a spec unless the missing dimensions are high-risk (e.g., multi-file + ambiguity but no new behavior might be a tricky refactor worth documenting).
- **0–1 yes** → skip the spec. Go straight to implementation with a good prompt.

The goal is to be deliberate, not maximal.

---

## The copy-paste template

Paste this block at the top of every spec you draft. Check the boxes honestly:

```markdown
## Spec-Ready Checklist

- [ ] This change touches more than one file or more than one module.
- [ ] This is new behavior (not a refactor, rename, or in-place cleanup).
- [ ] There is ambiguity a written decision would resolve.
- [ ] I can write 3+ testable acceptance criteria.

**Decision:** [Write spec / Skip spec]
**Reasoning:** [One line on why]
```

Keep the block in the committed spec once you've checked it — it's documentation of why the spec exists. Reviewers see it and can push back if the gate was misapplied.

---

## Worked examples

**Ticket: "Fix typo in the error message for the /login endpoint."**

- Multi-file? No.
- New behavior? No.
- Ambiguity? No.
- 3+ acceptance criteria? Maybe one — "error message reads `Invalid credentials` not `Inavlid credentials`." Not three.

→ 0 yes. Skip the spec. Just prompt.

**Ticket: "Add a weekly-summary feature that calls an AI prompt on demand."**

- Multi-file? Yes (endpoint, service, prompt file, UI).
- New behavior? Yes.
- Ambiguity? Yes (date range semantics, summary format, who triggers).
- 3+ acceptance criteria? Yes easily (HTTP contract, date range bounds, summary content shape, performance).

→ 4 yes. Write the spec.

**Ticket: "Extract the EntryValidator class from OrderProcessor."**

- Multi-file? Yes (two files minimum).
- New behavior? No.
- Ambiguity? No — the goal is clear.
- 3+ acceptance criteria? Maybe — "no behavior change," "existing tests pass," "public API of OrderProcessor unchanged." That's three, weakly.

→ 2 yes. Judgment call. Probably skip the spec; a good prompt with the class references will do. But if the OrderProcessor is load-bearing, a one-page spec preventing regressions pays for itself.

**Ticket: "Add rate limiting to /auth/login."**

- Multi-file? Usually yes (middleware + config + tests).
- New behavior? Yes — requests that used to succeed now fail.
- Ambiguity? Yes (limit per IP or per user? lockout duration? error response shape?).
- 3+ acceptance criteria? Yes.

→ 4 yes. Write the spec.

---

## When the gate is wrong

The checklist will occasionally tell you to write a spec that turns out to be five lines of obvious content, or to skip a spec that then drifts badly in implementation. Two habits help:

- **After the feature ships, reflect once.** Was the spec (or the skip) the right call? Note the miss. Over time the pattern shows up and you recalibrate.
- **When in doubt, write *less spec* rather than *no spec*.** A one-page spec for a medium ticket is rarely wasted. A 10-page spec for the same ticket usually is.

The goal is the minimum spec that does its job, not the maximum spec that covers every case.

---

## Common mistakes

- **Gating by "I have time today."** Whether you have time to spec doesn't change whether the ticket warrants one. Decide on merit, not calendar.
- **Treating the checklist as optional.** Skipping the gate for "obviously worth speccing" items means the discipline erodes over time. Run the checklist every time, even if it takes 10 seconds.
- **Writing a spec to feel productive.** Specs are for clarity, not for performance of rigor. If the gate says skip, skip.

---

## Key Takeaways

- Not every ticket warrants a spec. The gate is four questions: multi-file change, new behavior, ambiguity, 3+ testable acceptance criteria. Three yeses → write the spec.
- The checklist block belongs *in* the committed spec. Reviewers see why the spec exists and can push back if the gate was misapplied.
- When in doubt, write less spec rather than no spec. A short, focused spec for a medium ticket is rarely wasted; a bloated spec for a small ticket usually is.

---

## External References

> These links are supplementary — not required reading before the session.

- **GitHub — Issue templates as spec starters** — the shape of a good ticket is adjacent to the shape of a good spec · https://docs.github.com/en/communities/using-templates-to-encourage-useful-issues-and-pull-requests
- **RFC 2119 — requirement level keywords** — "must / should / may" vocabulary for acceptance criteria · https://www.rfc-editor.org/rfc/rfc2119

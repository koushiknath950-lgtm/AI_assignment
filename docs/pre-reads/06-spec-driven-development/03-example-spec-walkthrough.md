# Example Spec: Walkthrough
<!-- session: 06-spec-driven-development · estimated read: ~10 min -->

**What this covers:** A complete Spec-kit spec for a real feature — "export entries as JSON" from the DevLog reference project — with section-by-section commentary on why each piece is shaped the way it is.

---

## The feature

The DevLog app needs an export feature: given a date range, produce a JSON dump of the user's entries that they can download or POST to an archive service. Medium-sized — touches the backend, needs auth, has format decisions.

This is the kind of ticket that's worth a spec: multi-file change, new behavior, some ambiguity worth resolving upfront. Small enough to fit one sprint, big enough to benefit from a contract.

---

## The full spec

Below is what ends up at `specs/export-entries/export-entries.md` after `/specify` completes. Read it once end to end before the commentary.

```markdown
---
feature: export-entries
status: ready
version: 1.0
author: aditya
reviewers: [platform-eng]
---

# Export Entries as JSON

## Problem Statement
Users need to export their DevLog entries for personal archival and for
migration to other tools. Today the only option is manual copy-paste,
which doesn't preserve tags or dates reliably. Requested by 4 users in
the last quarter.

## Non-Goals
- Not supporting export formats other than JSON (no CSV, Markdown, or PDF).
- Not supporting exports across users (single-user only).
- Not supporting streaming/paginated export — bounded by date range.
- Not supporting encryption or compression at this layer.

## Acceptance Criteria
1. `GET /api/entries/export?from=YYYY-MM-DD&to=YYYY-MM-DD` returns HTTP 200
   with `Content-Type: application/json` when called by an authenticated user.
2. The response body is a JSON array of entries, each with fields
   `id`, `date`, `title`, `body`, `tags` (array), `author_id`, `created_at`.
3. Entries are ordered by `date` ascending; ties broken by `created_at` ascending.
4. If the date range exceeds 365 days, the endpoint returns HTTP 400 with a
   message `date_range_too_large` and the user's max allowed range.
5. If the date range contains zero entries, returns HTTP 200 with `[]`.
6. An unauthenticated request returns HTTP 401.
7. A request for another user's entries (via forged query) returns HTTP 403
   for known users, HTTP 401 for unknown.
8. Response is wall-clock under 2 seconds for a 90-day range on the
   reference dataset (seeded fixture).

## Constraints
- Backend: existing .NET 8 / EF Core stack. No new NuGet packages.
- Auth: existing `IAuthContext.CurrentUserId` — do not bypass.
- Logging: `ILogger<EntriesExportService>` with structured properties;
  log entry count and duration on success, exception on failure.
- Storage: reads from Postgres via the existing `EntriesRepository`.
- No frontend work in this spec — UI is a follow-up ticket.

## Out of Scope
- Scheduling recurring exports.
- Webhooks or callback-based export.
- Import of previously exported files.
- Admin-level export of another user's data (separate spec, tied to
  compliance workflow).

## Open Questions
- Should the response include a schema version field at the top level so
  future imports can migrate? Defaulting to YES pending review.
- Do we need rate-limiting on this endpoint? Assume existing global rate
  limit is sufficient; revisit if 400s appear in logs.

## Spec-Ready Checklist
- [x] Problem stated in under 3 sentences.
- [x] At least 3 non-goals.
- [x] Acceptance criteria are testable and numbered.
- [x] Constraints reference the existing stack and conventions.
- [x] Open questions named, not papered over.

## References
- `AGENT.md` — section `Conventions`, subsection `API endpoints`.
- `prompts/export-entries-review.md` — review rubric for this spec.
- Related ticket: DEVLOG-412.
```

---

## Section-by-section commentary

### Frontmatter

The YAML block carries metadata the team uses for tracking: feature name, status, version, author, reviewers. Status moves through `draft → ready → implementing → done`. Version bumps when requirements change after implementation starts — it prevents silent scope creep.

### Problem Statement

Three sentences. No more. The first says *what* is missing. The second says *why* it's missing. The third cites evidence that someone actually wants it. If you can't write the problem in three sentences, you don't understand the problem yet — writing more won't help.

Notice what's *not* here: no solution description, no architecture musing, no "we could use X library." The problem statement is strictly about the problem.

### Non-Goals

Four bullets, each one a decision to *exclude* something a reasonable reader might have assumed was included. This is often the highest-leverage section in the whole spec — it stops the agent (and the developer) from building features that weren't asked for.

"Not supporting CSV" closes off a conversation that otherwise happens mid-implementation. "Not supporting streaming" prevents the agent from over-engineering a simple endpoint into a chunked response handler.

### Acceptance Criteria

Eight numbered, testable statements. Each one is something a test could assert. "The endpoint returns markdown" is not an acceptance criterion — "GET /api/entries/export?from=YYYY-MM-DD&to=YYYY-MM-DD returns HTTP 200 with `Content-Type: application/json` when called by an authenticated user" is.

Notice the pattern: happy path, bounds, error cases, performance. All four categories present. The review agent in Session 5 uses this list as the rubric — each checkbox gets verified against the implementation.

The performance criterion (#8) names a fixture dataset. This is intentional — "under 2 seconds" without a dataset is unmeasurable and becomes a source of disputes.

### Constraints

Five bullets that pin the stack, auth model, logging, storage, and scope. Every bullet references *existing* infrastructure — "the existing `IAuthContext.CurrentUserId`," "the existing `EntriesRepository`." This is deliberate: the agent shouldn't invent new abstractions when the project has answers already.

"No new NuGet packages" is the single most useful line in most specs. It prevents the agent from reaching for `Newtonsoft.Json` when the project standardized on `System.Text.Json` two years ago.

### Out of Scope

Similar to non-goals, but different in flavor. Non-goals are what we're *not* doing in this feature. Out-of-scope is adjacent work that will happen *later*, as separate tickets. The distinction matters: non-goals are final; out-of-scope items have a future home.

### Open Questions

Two items, both with a *default position*. "Defaulting to YES pending review" is a real commitment — if no one pushes back, that's the decision. Open questions without a default just hang; with a default, they force resolution.

The trap to avoid: using open questions as a dumping ground for things you haven't thought about. Each open question should have a default and a deadline implicit in "pending review."

### Spec-Ready Checklist

The checklist from Pre-read 4, completed in-line. This is the gate that says the spec is worth the agent's time. An unchecked box means the spec isn't ready for `/plan`.

### References

Links to `AGENT.md` sections, review prompts, and the originating ticket. The spec is the entry point; the references are the rest of the context the agent (or a reviewer) needs.

---

## What this spec enables

Once committed, this spec drives:

- `/plan` produces `export-entries.plan.md` — which files to touch, in what order.
- `/tasks` produces `export-entries.tasks.md` — numbered, bounded tasks.
- `/implement` executes the tasks; each output is reviewed against the spec.
- The review Custom Agent (Session 5) uses acceptance criteria as its rubric.
- The PR links the spec and includes a review-against-spec log.

The spec is the load-bearing artifact. Everything downstream refers back to it.

---

## What this spec deliberately avoids

No prose walls. No design diagrams (those would go in the `.plan.md`). No discussion of *how* — that's the plan's job. No speculative future features ("and later we could add…") — those live in out-of-scope or in a different spec entirely.

A spec that tries to be the design doc, the PR description, and the future-work wishlist fails at all three jobs. Keep it narrow.

---

## Key Takeaways

- A strong spec is short, testable, and boring. Problem in 3 sentences, 4–8 acceptance criteria as testable statements, explicit non-goals, constraints referencing *existing* infrastructure.
- Non-goals and open-questions-with-defaults are the highest-leverage sections. Non-goals stop unrequested features; defaults in open questions force resolution instead of indefinite hang.
- The spec is the ground truth for implementation and review. Acceptance criteria become the review rubric; constraints stop the agent from inventing new abstractions.

---

## External References

> These links are supplementary — not required reading before the session.

- **GitHub — Spec-kit examples folder** — sample specs from the Spec-kit repo · https://github.com/github/spec-kit/tree/main/examples `[verify URL]`
- **Anthropic Cookbook** — runnable projects with spec-driven examples · https://github.com/anthropics/anthropic-cookbook

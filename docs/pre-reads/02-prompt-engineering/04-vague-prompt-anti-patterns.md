# Vague Prompt Anti-Patterns: A Before/After Gallery
<!-- session: 02-prompt-engineering · estimated read: ~5 min -->

**What this covers:** The four most common vague-prompt shapes, what each one produces, and the specific rewrite that fixes it.

---

## Why vague prompts fail

Models produce output matching the shape of what you asked for. A vague prompt has three properties: no specific task, no stated constraints, no expected output. That leaves the model to guess on all three axes. You get a plausible-but-generic response that almost never matches what you wanted.

The fix is never "more context." The fix is "sharper context" — more specificity in the four parts of R/T/C/E, not more paragraphs.

---

## Anti-pattern 1 — "Fix this"

**Bad:**

> "Fix this."
> [pastes 200 lines of code]

What the model does: scans for any issue it can spot, often the wrong one. Fixes a typo when you wanted a concurrency fix. Rewrites the whole function when you wanted a one-line change.

**Rewrite:**

> "In the pasted code, fix the N+1 query in `OrdersController.GetAll`. Use EF Core's `.Include()` to eager-load the `Customer` navigation. Do not change the method signature or behavior beyond the query. Return a unified diff."

What changed: the task names the specific symbol, the specific technique, and the scope. The model goes straight to the fix.

---

## Anti-pattern 2 — "How should I do this"

**Bad:**

> "How should I handle retries in this API call?"

What the model does: delivers a chatty essay about retry strategies generally. Mentions exponential backoff, circuit breakers, idempotency, jitter, and five libraries. You have to parse the answer to extract anything useful.

**Rewrite:**

> "In the pasted `UsersApi.fetchById` method, add retry logic. Return a bullet list of three retry approaches (simple retry, exponential backoff, circuit breaker). For each, one-line pros and one-line cons, and which one you recommend for this call. Do not write code yet."

What changed: expected-output is now a three-row comparison. The "no code yet" clause keeps it exploratory — code comes after you pick an approach.

---

## Anti-pattern 3 — "Add caching"

**Bad:**

> "Add caching to this service."

What the model does: picks a caching library at random (Redis, MemoryCache, a hand-rolled dictionary). Introduces a new dependency. Wires it in a pattern that doesn't match the rest of the project.

**Rewrite:**

> "Add caching to `UserService.GetByEmail` using our existing `ICacheService` abstraction (injected via constructor). Cache key format: `user:email:{email-lowercased}`. TTL: 5 minutes. Invalidate on `UpdateUser`. Do not introduce new NuGet packages. Do not change the public interface of `UserService`."

What changed: constraints pin the abstraction, the key format, the TTL, the invalidation rule, and the avoid-list. The model stops guessing and implements to spec.

---

## Anti-pattern 4 — Wall-of-code dump

**Bad:**

> [pastes 2,000 lines spanning 8 files]
> "Refactor this for clarity."

What the model does: tokens get spent reading; attention drifts; the response is either superficial (renames a few variables) or hallucinates across files it saw but didn't retain.

**Rewrite:**

> "In `OrderProcessor.Process` (pasted, 40 lines), extract the validation block (lines 12–28) into a new method `ValidateOrder` on the same class. Keep the public method signature stable. Add a doc comment to the new method. Return a unified diff against `OrderProcessor.cs` only."

What changed: scope shrank from "8 files" to "40 lines." The specific extraction target is named. The model's attention lands on the one thing that matters.

The general rule: paste the 30 lines that matter and reference the rest by filename. "More context" is rarely the fix; "sharper context" is.

---

## The pattern under the patterns

All four anti-patterns share a root cause: missing expected-output, missing constraints, or missing specific task scope. The rewrite in every case adds two or three sentences and saves two or three refinement rounds.

A useful self-check before sending a prompt: can you predict the *shape* of the output (file, diff, list, JSON, paragraph)? If not, the Expected Output clause is missing. Can you predict what the model won't invent? If not, the Constraints clause is missing.

Two sentences added up front beats three rounds of "no, not like that."

---

## Key Takeaways

- Every vague prompt has a specific rewrite. Four common shapes — "fix this," "how should I," "add X," and wall-of-code — each have a one-paragraph fix.
- The fix is never more context. The fix is sharper context — specific task scope, stated constraints, explicit expected output.
- Self-check before sending: can you predict the output's shape? Can you predict what the model won't invent? If either is "no," the prompt is missing a part.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Be clear, direct, and detailed** — the principle the rewrites apply · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/be-clear-and-direct
- **Anthropic — Prompt engineering interactive tutorial** — worked examples of vague → specific · https://github.com/anthropics/prompt-eng-interactive-tutorial
- **OpenAI — Six strategies for getting better results** — parallel taxonomy of specificity strategies · https://platform.openai.com/docs/guides/prompt-engineering/six-strategies-for-getting-better-results `[verify URL]`

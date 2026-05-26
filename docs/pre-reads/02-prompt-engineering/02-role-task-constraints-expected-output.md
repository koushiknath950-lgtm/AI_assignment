# Role / Task / Constraints / Expected-Output: A One-Page Framing
<!-- session: 02-prompt-engineering · estimated read: ~5 min -->

**What this covers:** The four parts of a production-grade prompt, what each one does, and the one part developers skip most often.

---

## The four parts

Every effective prompt has four components. Miss one and you usually lose a refinement round.

1. **Role** — who the model is pretending to be.
2. **Task** — the specific action to perform.
3. **Constraints** — what to include, exclude, and conform to.
4. **Expected Output** — the exact shape of the response you want back.

The four compose. You can hit them in any order, but all four should be present.

---

## Role

The role sets voice, rigor, and domain priors.

Examples:

- "You are a senior .NET engineer reviewing a PR for concurrency bugs."
- "You are a reluctant code reviewer who pushes back on style changes."
- "You are a security auditor. Assume every input is hostile."

A role is not a flourish — it is a configuration. A "senior" engineer asks clarifying questions. A "reviewer" flags issues rather than rewriting. A "security auditor" thinks in threat models. Pick the role that matches the work.

---

## Task

The task is the single sentence that answers "what do you want done?" in specific terms.

Weak:

- "Fix this."
- "Improve the code."
- "Help me with this bug."

Strong:

- "Fix the off-by-one at the last page of `PaginatedResults.Slice`."
- "Extract the parsing logic into `RequestParser`; keep public method signatures stable."
- "Identify the race condition in `OrderQueue.Enqueue` and propose a lock-free fix."

The rule: a good task sentence names the symbol, the scope, and the outcome.

---

## Constraints

Constraints stop the model from inventing or drifting. They state what to use, what to avoid, and what to conform to.

Typical constraints for engineering work:

- Stack: "Use .NET 8, no .NET Framework APIs."
- Packages: "Do not introduce new NuGet packages."
- Style: "Follow the existing naming convention — `camelCase` for locals, `PascalCase` for public members."
- Behavior: "Do not change the public interface."
- Verification: "Every suggested change must match a symbol that exists in the pasted code."

Constraints are the strongest lever against hallucination. "Use only the APIs present in this file" or "if unsure, say so" will prevent most invented-API outputs.

---

## Expected Output

This is the part developers skip. It answers: what format, what sections, what shape?

Examples of good expected-output clauses:

- "Return a unified diff. No prose preamble, no explanation."
- "Return a bullet list of three approaches, each with a one-line trade-off."
- "Return one-line JSON: `{ \"severity\": \"...\", \"fix\": \"...\" }`."
- "Return the function only. Do not wrap in code fences. Do not include the class."

Expected output is high-leverage because the model matches what you ask for. Ask for a diff and you get a diff. Ask for JSON with two fields and you get JSON with two fields. Say nothing and you get a chatty paragraph you have to parse by hand.

---

## The part developers skip most

In training cohorts, **Expected Output** is the most underused of the four. The reason is habit: chat interfaces condition us to expect prose replies, so we don't think to specify a different shape.

A two-minute rewrite usually proves the point. Take a prompt you wrote last week, add one expected-output sentence, rerun it. The output is noticeably sharper and faster to use.

---

## Worked example

**Before (one-line, all-four-missing):**

> "Add rate limiting to the login endpoint."

**After (R/T/C/E):**

> **Role:** You are a senior Node.js engineer.
> **Task:** Add IP-based rate limiting to the `/auth/login` route.
> **Constraints:** Use the existing `express-rate-limit` dependency. Limit: 5 requests per minute per IP. Do not change any other middleware. Follow the logging convention in `middleware/logging.js`.
> **Expected Output:** A unified diff against `routes/auth.js`. No explanation.

The second version is longer. It also converges in one turn instead of three. That's the trade.

---

## Key Takeaways

- R/T/C/E is four parts: who the model is (Role), what to do (Task), what to honor (Constraints), and what to return (Expected Output). All four should be present.
- Expected Output is the most-skipped part — adding it alone usually saves one refinement round.
- Constraints are the strongest hallucination reducer. "Use only APIs in this file" and "if unsure, say so" prevent most invented-API outputs.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Be clear, direct, and detailed** — the core principle R/T/C/E operationalizes · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/be-clear-and-direct
- **Anthropic — Giving Claude a role** — when and how role prompting helps · https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/system-prompts `[verify URL]`
- **OpenAI — Prompt engineering best practices** — the same principles from a different lineage · https://platform.openai.com/docs/guides/prompt-engineering

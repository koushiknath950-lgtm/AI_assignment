# Hallucination Taxonomy: The Three Levels You'll See This Week
<!-- session: 01-foundations-responsibility · estimated read: ~5 min -->

**What this covers:** The three levels of hallucination AI coding tools produce, what each looks like in real code, and why each needs a different verification posture.

---

## Why a taxonomy

"The AI made something up" is true but useless. The three failure modes have different causes, different detection methods, and different consequences. Naming them makes them catchable.

---

## Level 1 — Invented APIs

**What it looks like:** The model calls a function, class, method, or library symbol that does not exist. The call reads plausibly — reasonable name, reasonable arguments — but the symbol is not in the library at the version you're using.

**Examples:**

- `bcrypt.encryptPassword(plain)` when the actual method is `bcrypt.hash(plain, saltRounds)`.
- `Array.prototype.sortBy` on a plain JS array, which doesn't exist in the standard library.
- `pd.DataFrame.rename_axis_columns(...)` — spliced together from two real pandas methods.

**Why it happens:** Training data contained many similar APIs. The model interpolates a name that fits the shape.

**How to catch it:** Compile. Run. Execute a unit test. The compiler, linter, or runtime catches Level 1 every time — *if you actually run the code.* The anti-pattern is committing AI-generated code that looks right but was never executed.

---

## Level 2 — Wrong logic

**What it looks like:** The code compiles, runs, and often even passes shallow tests. But the behavior is wrong — wrong edge cases, wrong ordering, wrong boundary conditions, wrong assumptions about the input.

**Examples:**

- A pagination function off-by-one at the last page.
- A retry loop that retries on success instead of failure.
- An auth middleware that returns `200` when token decode throws.
- A database migration that drops a column before copying its data to the new column.

**Why it happens:** The model learned the general shape of a solution but missed a specific constraint in your codebase or spec. Tests it generates alongside often share the same blind spot.

**How to catch it:**

- Read the code, not just the diff summary.
- Trace an edge case by hand before merging.
- Never trust AI-generated tests as verification of AI-generated code — they frequently hallucinate together.
- Pair Level-2-prone changes with a human code review, not just a test suite.

---

## Level 3 — Plausible-but-false claims

**What it looks like:** The model *says* something authoritative about the code, library, tool, or environment that is simply false. "This library handles concurrency safely." "This function is O(log n)." "This deprecation was removed in version 3." The code might even be correct — the claim isn't.

**Examples:**

- "`Node.js fs.readFileSync` is safe in a hot path" — it blocks the event loop.
- "React's `useEffect` runs synchronously after render" — it runs asynchronously after paint.
- "This regex is linear-time safe" — it catastrophically backtracks on `(a+)+b`.

**Why it happens:** The model is optimizing for fluent, confident prose. Confidence and truth are separate variables. It has no built-in uncertainty signal in its output.

**How to catch it:** This is the hardest level. Strategies:

- Cross-check any factual claim about a library or runtime against the docs *before* you rely on it.
- Treat performance claims, security claims, and thread-safety claims as always unverified.
- When the model explains *why* its code works, verify the explanation independently — code can be right for the wrong reason, and the wrong reason may bite on a future edit.

---

## Verification posture for Session 1

Session 1's hands-on exercise includes a "hallucination hunt" against a sample AI-generated PR. You'll be asked to find at least one example of each level. Go in expecting:

- **Level 1** will be caught by the compiler or linter if you run the code.
- **Level 2** will only be caught by reading carefully and testing edge cases.
- **Level 3** will only be caught by checking claims against primary sources.

Merging AI-generated code without running it is not review. Running it without reading it is not review either. Both matter.

---

## Key Takeaways

- Three levels: invented APIs (Level 1) · wrong logic (Level 2) · plausible-but-false claims (Level 3). Each needs a different verification method.
- Running the code catches Level 1 every time. The failure mode is not running it before merging.
- Level 3 is the hardest — the model is fluent about things it does not know. Default to verifying non-obvious claims against docs.

---

## External References

- **Anthropic — Reducing hallucinations** — guidance for constraining model output · https://docs.anthropic.com/en/docs/test-and-evaluate/strengthen-guardrails/reduce-hallucinations
- **A Survey on Hallucination in Large Language Models** — academic taxonomy of hallucination types · https://arxiv.org/abs/2311.05232
- **Simon Willison — "Hallucinations in code are the least dangerous form"** — practitioner essay on why code hallucinations get caught faster than prose hallucinations · https://simonwillison.net/2025/Mar/2/hallucinations-in-code/ `[verify URL — search Simon Willison's blog if not found]`

# Prompt Caching Mechanics
<!-- session: 08-orchestration-cost-advanced · estimated read: ~10 min -->

**What this covers:** How prompt caching works, what qualifies as a cache hit, where the TTL matters, the habits that protect cache hits through a long session, and the daily hygiene that makes caching compound instead of cost.

---

## Why caching matters

Most developers think of caching as an ops concern — "Anthropic takes care of it." It isn't. The *structure of your prompts* decides whether caching helps you or not, and that's an engineering decision you make on every call.

The payoff is real. A cached prefix is cheaper (often ~1/10 the per-token cost of an uncached read) and faster. For a team that runs AI-assisted work all day, cache-aware habits save real money — and more importantly, compound across every session.

---

## What caching actually does

Prompt caching lets a model runtime store a *stable prefix* of your context and reuse it on subsequent calls. When you send a prompt, the runtime checks: is this prefix (system prompt + any files + early turns) identical to something I've seen recently? If yes, it serves the prefix from cache and only processes the new tail.

Two properties matter:

- **Prefix-based.** Caching works from the start of the context onward. A change early in the context invalidates everything after it. A change at the end doesn't affect earlier cached content.
- **TTL-bounded.** Cached prefixes don't live forever. For Anthropic's ephemeral cache, the window is typically around 5 minutes (verify current specs — TTLs evolve). If you don't hit the cache within the window, it expires.

The mental model: the runtime remembers the first N tokens for 5 minutes. Same first N tokens next turn → cheap. Different first N tokens, or more than 5 minutes gap → full price.

---

## What qualifies as a cache hit

Three conditions must hold for a call to hit cache:

1. **The prefix is byte-identical** to a prior call (up to the cache-point marker, if the API uses them).
2. **The model and configuration match.** Different model, different cache.
3. **The cached prefix hasn't expired.** Within the TTL window.

A single byte difference early in the prompt — a trailing space, a reshuffled sentence, a different timestamp — is a full cache miss. Caching is not fuzzy.

---

## The cache windows you care about

Anthropic's prompt caching has at least two tiers worth knowing (verify against current docs — this evolves):

- **Ephemeral cache (~5 minutes).** Default for most uses. Stores prefixes briefly; intended for caching within a single session or a tight loop of calls.
- **Extended cache (longer).** For long-lived content — big docs, large system prompts. Longer TTL, different pricing. Opt-in via API marker.

For most daily work, you're in the ephemeral window. Which means: if your agent sits idle for 10 minutes mid-session, your next call starts from scratch. This is the single biggest "why did my next call cost so much" question, and it's usually the answer.

---

## What to put in the cached prefix

The goal is a *large, stable* prefix that repeats call after call. Typical anatomy of a well-cached prompt:

```
[system prompt with role + global rules]          ← stable, always same
[AGENT.md contents]                                ← stable across session
[tool schemas for MCP + built-ins]                 ← stable across session
[early decisions in the session]                   ← stable after settled
─── cache point ───
[current turn's task description]                  ← the only volatile part
```

Everything above the cache point is cached. Everything below is new tokens priced at full rate. The bigger the above-the-line content, the more you save per turn.

Two implications:

- **Put stable content first.** System prompts, AGENT.md, tool schemas — these belong at the top, before any turn-specific content.
- **Put volatile content last.** The user's current question, today's timestamp, the file path being edited. These live below the cache point so they don't bust the prefix.

---

## The ways you bust the cache

Most cache misses aren't randomness — they're specific patterns. Watch for these:

### 1. Rewriting `AGENT.md` mid-session

You edit `AGENT.md` to fix a convention. The tool re-reads it on next turn. The content changes → the prefix changes → cache miss for the rest of the session.

Fix: edit `AGENT.md` between tasks, not during. If you must change it mid-session, accept the cost on the first call after.

### 2. Reshuffling the system prompt

You "improve" the system prompt by reordering sections, or a tool inserts a timestamp into the system prompt on every run. Either breaks the prefix.

Fix: keep the stable prefix actually stable. Don't add a "current time" field to the top of the system prompt — put it in the per-turn payload at the end.

### 3. Session gaps beyond the TTL

You start a task, take a 15-minute meeting, come back. The 5-minute window is long gone; your next call is full-price.

Fix: if you're stepping away, send a no-op prompt before you leave ("summarize what we have so far" is fine) to refresh the cache TTL, or accept the miss and plan around it. For long gaps, consider using the extended-cache tier if the prefix is worth it.

### 4. Compaction (Session 3)

Compaction rewrites your prior turns into a summary. The prefix of the conversation *changes*. Full cache miss after compaction.

Fix: compaction is still often the right trade when context is bloated — but know the caching cost. Don't compact reflexively on a well-cached, small context.

### 5. Subtle differences between parallel agents

You spawn three parallel agents with "the same" system prompt that differs in one line. None of them hit the cache the first spawn; only the second spawn of each specific variant does.

Fix: standardize the parts that can be standardized. Per-agent variation goes at the end, not the beginning.

---

## Seeing caching in practice

Most tools expose cache metrics. In the Anthropic API responses, you see:

- `input_tokens` — uncached tokens processed.
- `cache_creation_input_tokens` — new tokens written to cache this turn.
- `cache_read_input_tokens` — tokens served from cache this turn (cheap).

A healthy long session looks like: first turn has a big `cache_creation` number, subsequent turns have big `cache_read` and small `input_tokens`. If you see `input_tokens` growing every turn while `cache_read` stays small, you're busting the cache somewhere.

Claude Code and other hosts surface this metric in different ways — dashboards, verbose logs, billing pages. Find where it is in your tool and look at it occasionally. The first time you notice a pattern (e.g., your Mondays cost 3x your Fridays because of something you do on Monday mornings), you can fix the cause.

---

## The cost of caching itself

Writing to cache isn't free. The `cache_creation` tokens are priced higher than uncached input tokens — typically around 1.25x. The deal is: you pay a small premium once to write, then get a big discount (often 0.1x) on every read within the TTL.

Implication: caching loses on single-turn calls (you write but never read). It wins starting at the second call within the window. For a long session with 10+ turns, caching is a huge net win. For a 2-turn one-off, it may break even or lose.

Most tools handle the decision automatically — Claude Code marks the cache points for you based on heuristics. You don't usually tune this, but knowing the math tells you why a one-shot call feels expensive and a long session feels cheap.

---

## How Session 3 feeds into this

Session 3's context hygiene is the foundation for caching:

- A stable, sharp `AGENT.md` → a large, stable prefix → bigger cache wins.
- Narrow context (paste 30 lines instead of 2,000) → smaller prefix, but less to invalidate → more predictable caching.
- Compaction discipline → fewer accidental cache busts mid-session.

If Session 3's habits aren't in place, caching doesn't help you. The two sessions compose.

---

## Common mistakes

- **Assuming caching is automatic and uninteresting.** It's automatic; it's not uninteresting. The structure of your prompts decides whether it helps.
- **Inserting "dynamic" fields at the top of the system prompt.** Current time, current user, current branch. Each one breaks the prefix.
- **Compacting reflexively.** Compaction is a cache bust. Compact when context is bloated; don't compact on a small, cached context just out of habit.
- **Running many one-shot calls instead of one long session.** Each one-shot misses the cache. Batch related work into one session when reasonable.
- **Never looking at the cache metrics.** You can't optimize what you don't observe.

---

## Key Takeaways

- Prompt caching works on a **stable prefix**. Put system prompts, AGENT.md, and tool schemas at the top (stable); put the current turn's task at the bottom (volatile). A single byte of drift early in the context is a full cache miss.
- The ephemeral cache TTL is short (typically ~5 minutes) — a 15-minute meeting gap costs you the cache. Compaction, AGENT.md edits, and timestamp fields in the system prompt are the most common cache busts.
- Caching compounds. The first call is more expensive (write); every subsequent call within the TTL is much cheaper (read). Long, focused sessions with stable prefixes are where caching pays. Short one-shot calls get little benefit.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Prompt caching** — cache semantics, TTLs, and scope · https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching
- **Anthropic — Pricing** — cache read / cache write vs uncached pricing · https://www.anthropic.com/pricing
- **Anthropic — Context windows** — how context size interacts with caching · https://docs.anthropic.com/en/docs/build-with-claude/context-windows

# Compaction Mechanics in Claude Code
<!-- session: 03-context-and-memory · estimated read: ~10 min -->

**What this covers:** What compaction is, when Claude Code triggers it automatically versus when you invoke it manually, what gets preserved, what gets dropped, and how to verify you didn't lose something load-bearing.

---

## The problem compaction solves

Every model has a finite context window. Even the 1M-token window on Claude Opus 4.x fills up in a long session — tool calls, file reads, intermediate outputs, and your back-and-forth all accumulate. When the window fills, two bad things happen:

1. **Cost climbs.** Every turn re-sends the full conversation. Doubling the context roughly doubles the per-turn cost.
2. **Quality drops.** Attention spreads thin. The model forgets constraints you set early, re-reads files it already read, and invents details it would have gotten right in a fresh session.

Compaction is the tool's answer. It summarizes the prior conversation into a compressed form, keeps the important bits, drops the rest, and continues the session with a smaller, sharper context.

The alternative to compaction is starting a fresh session — which also works, but loses continuity. You have to re-establish what you were doing. Compaction keeps the thread.

---

## What compaction actually does

Mechanically, compaction is a summarization step performed by the model itself. The tool:

1. Freezes the current conversation state.
2. Asks the model to produce a structured summary: what was the user trying to do, what decisions were made, what files were modified, what constraints were agreed, what's the next step.
3. Replaces most of the prior turns in context with that summary.
4. Continues the session with the compact summary + the most recent turn(s) still verbatim.

The file reads, tool calls, and exploratory messages from earlier are gone from context. Only the distilled state remains. New turns proceed normally from that point.

---

## Auto-compact vs manual `/compact`

Claude Code has two compaction paths:

**Auto-compact** triggers when the context window is near its limit. The tool compacts in the background and tells you it happened. You don't have to do anything, but quality of the summarization is "best effort" — the model picks what to keep.

**Manual `/compact`** is the user-initiated version. You run the command when you sense context is getting noisy (output quality dropping, slow responses, repeated file rereads). You can also pass instructions: `/compact focus on the auth refactor decisions, drop the earlier logging discussion`. That gives the summarizer direction and usually produces a better compact than auto.

As a rule of thumb: let auto-compact handle emergencies. Use manual `/compact` proactively when you notice drift or when you finish one sub-task and are about to start another.

---

## What gets preserved

A good compaction keeps:

- **Decisions** — "we decided to use EF Core's `.Include()` over explicit joins." These shape future output.
- **Constraints** — "no new NuGet packages," "must match existing `ILogger<T>` format." Dropping these causes regressions.
- **Files modified** — the model remembers which files it changed and roughly what changed in them. The diff is not preserved verbatim; the intent is.
- **Open threads** — "next we need to write tests for the new repository methods." Continuity survives.
- **Error states** — failed tool calls that informed a pivot are kept if they shape current direction.

---

## What gets dropped

A good compaction drops:

- **Tool-call chatter.** The 40 lines of `ls`, `cat`, and `grep` output from early exploration.
- **Exploratory dead-ends.** Approaches you tried and abandoned. (Kept if the abandonment reason still shapes direction.)
- **Redundant file reads.** Files read three times mid-session are represented once in summary.
- **Raw file contents.** The model remembers "we read `OrdersController.cs`" — it doesn't preserve the 300 lines verbatim.

If you need the original file contents after compaction, re-read the file. Don't rely on the summary to carry them.

---

## When to compact

Four signals that it's time:

1. **Output quality drops mid-session.** Responses get vague, the model forgets constraints, or suggestions regress to patterns you already ruled out. The context is polluted.
2. **You hit or approach the context limit.** The tool warns you. At that point auto-compact will fire — or you can front-run it with manual `/compact` for a cleaner summary.
3. **You finish a sub-task.** Natural breakpoint: the refactor is merged, now you're starting a feature. Compact between them to avoid the refactor's tool-call noise polluting the feature work.
4. **You switch topics inside one session.** Moving from "debug the auth bug" to "add caching to the user service" is a new topic. Compact at the boundary so the caching work isn't distracted by auth residue.

Don't compact too early. If the session is short and focused, compaction just loses precision for no gain.

---

## The post-compaction check

Compaction is not lossless. The summarizer is a model, and it can drop something load-bearing. The single most important post-compact habit:

**Read the compaction summary before continuing.** It's usually shown to you inline. Skim for:

- Are the constraints you set still present?
- Are the decisions you made still recorded?
- Is the file list accurate?
- Is the "next step" framing correct?

If something critical is missing, re-state it in your next turn: "Before continuing — one constraint from earlier: we agreed not to introduce new NuGet packages. Keep that in effect." That single sentence restores it to context without restarting.

A concrete example from real sessions: the model compacts, and the summary drops a `[verify URL]` policy decision made 20 turns earlier. The next tool call hallucinates a URL the model would have refused to invent before compact. You catch it in review — or you don't, and it ships. Read the summary.

---

## Prevention: keeping context small

The best compaction is the one you never needed. A few habits delay compaction indefinitely:

- **Scope file references.** Paste the 30 lines that matter, not the whole file.
- **Use `AGENT.md` instead of pasting conventions.** Conventions in `AGENT.md` are auto-loaded and don't bloat per-turn context.
- **Use sub-agents for self-contained work.** A sub-agent runs in its own context; the parent only sees the result. This is the cleanest way to keep long sessions small.
- **End sessions at natural breakpoints.** Not every task needs a two-hour session. Two 45-minute sessions with a `/clear` between them often beat one sprawling session that needs compaction.

Compaction is a recovery tool. Don't plan the session around it.

---

## Interaction with prompt caching

One detail worth knowing: Anthropic's prompt caching caches the stable prefix of your context. A long unchanging prefix (like `AGENT.md` plus early decisions) becomes cheap to re-send on every turn. Compaction *rewrites* that prefix, which means you lose the cache and pay the full price on the next turn. The net is still a win if context was bloated — but it's a reason not to compact reflexively. If your context is well-scoped and the cache is hot, leave it alone.

---

## Key Takeaways

- Compaction summarizes prior turns into a compact state that preserves decisions, constraints, and the thread while dropping tool-call chatter, dead-ends, and raw file contents.
- Auto-compact fires at the context limit; manual `/compact` is proactive and lets you pass instructions. Prefer manual at natural breakpoints.
- Always read the post-compaction summary and re-state anything load-bearing that got dropped. Compaction is not lossless — treating it as such is the anti-pattern.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code: manage context across long sessions** — compaction, `/compact`, and auto-compact behavior · https://docs.anthropic.com/en/docs/claude-code/memory `[verify URL]`
- **Anthropic — Prompt caching** — how cached prefixes interact with long sessions · https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching
- **Anthropic — Context window best practices** — when to truncate, summarize, or restart · https://docs.anthropic.com/en/docs/build-with-claude/context-windows

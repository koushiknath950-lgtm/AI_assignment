# Memory vs Context: Two Different Primitives
<!-- session: 03-context-and-memory · estimated read: ~5 min -->

**What this covers:** Why context and memory are not interchangeable, what each one is for, and the single test that tells you which bucket a piece of information belongs in.

---

## Two primitives, two lifecycles

The phrase "add this to the model" is ambiguous — it can mean two very different things:

- **Context** is what the model sees *this turn*. Ephemeral. Engineered per invocation. When the session ends (or when you hit `/clear`), it's gone.
- **Memory** is what persists *across turns and across sessions*. Curated. Durable. You write to it deliberately, and it's still there tomorrow.

They live in different places, have different scopes, and fail in different ways. Conflating them is the root cause of noisy prompts, stale guidance, and wasted tokens.

---

## Context — the working desk

Context is everything the model has access to for the current reply: your prompt, the files you referenced, the output of any tool calls so far, and any project files the tool auto-loaded (like `AGENT.md`). Context is engineered *per turn* — you decide what to include and what to leave out every time you invoke the model.

Two properties matter:

- **Size is finite.** Even a 1M-token context window fills up. Every file you paste costs tokens the model could be spending on reasoning.
- **Signal-to-noise matters more than raw size.** A 200-line scoped paste beats a 2,000-line dump. The model's attention drifts in long contexts; it sharpens in narrow ones.

Good context discipline is about exclusion: "what do I leave out so the model focuses?"

---

## Memory — the filing cabinet

Memory is durable state the tool carries across sessions. Three common flavors you'll see:

- **Project memory** — shared with the team, committed to the repo (`AGENT.md` / `CLAUDE.md` / `.cursorrules`). This is the team's filing cabinet.
- **User memory** — personal preferences that travel with you across all projects ("I prefer terse summaries," "I'm a senior backend engineer"). Not committed.
- **Conversation memory** — model- or tool-managed notes that accumulate within a longer session and can optionally persist across sessions (Claude Code's `/memory` system, Cursor's memory features).

All three auto-load into context at session start. You don't paste them in — the tool handles that.

---

## Scope: project vs user

Both context and memory split along the same axis:

| | Project scope | User scope |
|---|---|---|
| **Context** | Files in the repo the tool auto-loads | Personal snippets you paste this session |
| **Memory** | `AGENT.md` (committed) | User-level memory (local config) |

A rule that applies to the team goes to project scope. A rule that's about *you* (your preferences, your role, your verbosity) goes to user scope. Mixing them creates confusion: a teammate shouldn't inherit your "always explain each step" preference because it lives in the repo.

---

## The test: "would you commit it?"

When you're deciding whether something belongs in memory, ask: *would I commit this to the repo?*

- Yes → project memory (`AGENT.md`).
- Only for me → user memory.
- Only for this task → neither. It's session context; let it die when the session dies.

The inverse test: when you're about to paste something into the chat for the third session in a row, it's a memory candidate. Transient belongs in context; repeated belongs in memory.

---

## The two common misuses

**Misuse 1 — using memory for transient state.** "Remember I'm working on the payments migration this week" is a task, not a rule. It goes stale in three days and then pollutes every future session with wrong context. Use a task tracker, not memory.

**Misuse 2 — using context when memory would fix it.** If every developer on the team pastes the same "we use Serilog, not Console.WriteLine" reminder, that's a project memory gap. Write it to `AGENT.md` once. Nobody pastes it again.

Both misuses have the same symptom: you keep re-explaining the same thing. The fix depends on whether the explanation is durable (memory) or one-off (leave it in context and move on).

---

## Auditing memory

Because memory is durable, stale entries silently mis-guide every future session. A stale "we use Angular 14" rule causes the model to suggest Angular 14 code long after the upgrade to 17. Two practices help:

- Review memory on the same cadence as other tech debt — quarterly at minimum.
- When a convention changes, update memory in the same PR that changes the code. Don't let them drift.

Memory is a commit. Treat it like one.

---

## Key Takeaways

- Context is ephemeral per-turn input; memory is durable across-session state. Different primitives, different lifecycles, different failure modes.
- Scope applies to both — project (team-shared) vs user (personal). Don't commit your personal preferences to project memory.
- The "would you commit it?" test decides where information goes. Transient → context. Repeated → memory. Stale memory is worse than no memory.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code memory** — project, user, and local memory scopes explained · https://docs.anthropic.com/en/docs/claude-code/memory
- **Anthropic — Context windows** — how context is priced and measured · https://docs.anthropic.com/en/docs/build-with-claude/context-windows

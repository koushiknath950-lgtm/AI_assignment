# Custom Agents / Sub-Agents: Authoring Guide
<!-- session: 05-harness-part-2-tools-agents-plugins-permissions · estimated read: ~10 min -->

**What this covers:** What a Custom Agent is, when to reach for one instead of a Skill or a longer prompt, the file format you'll author, and the decisions that shape a well-scoped agent (system prompt, tool access, context isolation).

---

## What a Custom Agent is

A Custom Agent is a specialized sub-agent with its own system prompt, its own restricted set of tools, and its own fresh context window. When the main agent delegates to it, the sub-agent runs, produces a result, and returns that result to the parent. The parent's context never sees the sub-agent's intermediate steps — just the output.

Three properties matter:

- **Isolated context.** Each Custom Agent starts with a clean window and its own system prompt. The parent's clutter stays in the parent.
- **Scoped tool access.** You grant only the tools the role needs. A reviewer gets `Read` and `Grep`; it does not get `Edit` or `Bash`.
- **Role-shaped.** The system prompt defines a narrow purpose — "You review diffs against our rubric" — not "You are a helpful assistant."

The mental model: a big-agent prompt is one generalist doing everything. Custom Agents are a small team with defined roles.

---

## When to use a Custom Agent vs a Skill vs a longer prompt

Three primitives can overlap. The decision rule:

- **Skill** — loaded into the *main* agent's context. Shares the main context window. Best when the work is a sub-task that stays in the main thread.
- **Custom Agent** — runs in a *separate* context window. Best when you want isolation: the work is long, the tool-call chatter shouldn't pollute the main thread, or the role needs a different tool set than the main agent.
- **Longer prompt** — just more text in the current turn. Best when the task is one-shot and doesn't need reuse.

Concrete examples:

- "When writing a migration, follow our migration format" → Skill (short, runs in main context).
- "Review this diff against our rubric and return a severity-ranked list" → Custom Agent (isolated, read-only tool access, runs in its own window).
- "Explain this one method to me" → plain prompt.

The Custom Agent case gets strong when you want parallelism, isolation, or a role with *different* tool permissions than the main agent.

---

## Typical roles

A handful of roles cover most team needs:

- **Research agent** — read-only tool access (`Read`, `Grep`, `Glob`, `WebFetch`). Gathers context before implementation. The parent asks "what do we know about X?" and gets a summary.
- **Implementation agent** — write access (`Read`, `Edit`, `Write`, `Bash`). Takes a spec and edits files. Usually called after research.
- **Review agent** — read-only. Checks the diff against a rubric or `AGENT.md`. Cannot modify code.
- **Security audit agent** — read-only, narrow focus. Looks for injection, secrets, auth issues. Returns findings, not fixes.
- **Test-writer agent** — write access scoped to `tests/`. Writes unit tests for a given file/module.
- **Doc-writer agent** — write access scoped to `docs/` or README sections.

Notice the pattern: *most* agents are read-only. Write access is the exception, not the default.

---

## File format

The canonical location in Claude Code is `.claude/agents/<name>.md` for project scope. The file is markdown with YAML frontmatter:

```markdown
---
name: review
description: >
  Reviews a diff against AGENT.md conventions and the team's review rubric.
  Returns a severity-tagged list of findings. Read-only: cannot modify files.
tools:
  - Read
  - Grep
  - Glob
  - Bash(git diff:*)
  - Bash(git log:*)
---

# Review Agent

You are a senior engineer reviewing a diff for correctness, convention match,
test coverage, and risk. You do not write code — you flag issues for the
author to fix.

## Your inputs
- The diff to review (usually from `git diff --cached` or a branch range).
- `AGENT.md` at the repo root — your source of truth for conventions.

## Review rubric
1. **Correctness** — does the change do what its description claims?
2. **Conventions** — does it match `AGENT.md`? Flag any violations.
3. **Tests** — is there coverage for new behavior?
4. **Risk** — subtle concurrency, null, perf, or security issues?

## Output
Return a bullet list grouped by section (Correctness / Conventions / Tests / Risk).
Each bullet tagged with severity: `(blocker)`, `(concern)`, `(nit)`. No prose
preamble. If nothing to flag in a section, say "No issues." under that heading.

## Constraints
- Do not edit files. If you think a fix belongs in code, flag it — don't apply it.
- If `AGENT.md` contradicts your default instincts, AGENT.md wins.
- If a reported issue depends on runtime behavior you can't verify, flag it as
  `(concern)` rather than `(blocker)`.
```

The fields worth learning:

- **`name`** — kebab-case identifier. Stable across versions.
- **`description`** — what the agent does and when to delegate to it. The main agent uses this to decide when to invoke the sub-agent.
- **`tools`** — explicit allowlist. Any tool not listed is unavailable. Patterns like `Bash(git diff:*)` narrow Bash to specific command prefixes.
- **Body** — the system prompt for the agent, written in second person ("You are…").

Check your tool version for the exact schema. The principles — scoped tools, role-shaped system prompt, explicit output format — are stable across versions.

---

## The single most important decision: tool scope

A common failure mode with Custom Agents is granting too many tools "just in case." This defeats the whole point of decomposition. Every tool you grant is a new surface for:

- **Scope creep.** An agent with `Edit` will eventually edit something you didn't want it to.
- **Cost.** Tools the agent doesn't need still fill its system prompt and reduce focus.
- **Risk.** `Bash` unrestricted is `rm -rf` waiting to happen.

Rule: start with zero tools and add only what the role demonstrably needs. A review agent needs `Read` and `Grep`. If it discovers it also wants `Bash(git diff:*)`, add it. Don't preemptively grant `Edit`, `Write`, `WebFetch`, or unrestricted `Bash`.

The tool list in the frontmatter is the agent's job description. Write it tightly.

---

## Delegation: how the parent calls the agent

Once the Custom Agent is committed in `.claude/agents/`, the main agent can delegate to it. In Claude Code this happens through the main agent's built-in Agent tool or via explicit invocation ("Use the review agent on this diff"). The specifics vary by tool — the mental model is: the parent constructs a task brief, passes it to the sub-agent, and gets a result back.

Two things to get right in the delegation:

- **Self-contained prompt.** The sub-agent doesn't see the parent's conversation. The delegation prompt must carry all the context the sub-agent needs. No "as we discussed earlier."
- **Clear expected output.** The parent will read the sub-agent's output and act on it. Specify the shape — "return a bullet list," "return JSON," "return a unified diff."

If you find yourself re-explaining the task to the sub-agent on every call, consider adding that framing to the agent's system prompt in the `.md` file.

---

## Running Custom Agents in parallel

Custom Agents can run concurrently. If you have three independent research questions, spawning three research agents in parallel is faster than running one three times. The parent waits for all to return, then synthesizes.

Two caveats:

- Parallel only works when the agents are *independent*. If Agent B needs Agent A's output, run them sequentially.
- Parallel spawning multiplies cost linearly. Three agents = roughly three times the tokens. Use when the wall-clock savings justify it.

---

## Common mistakes

- **Giving every agent `Edit` + `Bash` "just in case."** Defeats decomposition. Grant the two tools the role actually needs.
- **System prompt that reads like a generic "you are helpful."** The role isn't shaped. Re-write it around the specific job.
- **Delegating tasks the main agent could handle in two sentences.** Custom Agents are for the cases where isolation, scope, or parallelism pays off. Over-decomposition is a cost, not a virtue.
- **Skipping the output shape.** Without a stated shape, the sub-agent returns prose the parent then has to parse.

---

## Key Takeaways

- A Custom Agent is a sub-agent with its own system prompt, its own scoped tool access, and its own fresh context window. Use it when you need isolation, a different tool set, or parallelism — not for every sub-task.
- Start each agent with the *minimum* tool access the role needs. Most agents should be read-only; write access is the exception. A review agent does not need `Edit`.
- A well-shaped Custom Agent has a narrow role, a tight tool list, and an explicit output shape. The system prompt reads as a job description, not a personality description.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code sub-agents** — official authoring format, system prompt, tool scoping · https://docs.anthropic.com/en/docs/claude-code/sub-agents `[verify URL]`
- **Anthropic — Agents and tools overview** — agent architecture at the API level · https://docs.anthropic.com/en/docs/build-with-claude/tool-use `[verify URL]`
- **Anthropic Cookbook — agent patterns** — runnable agent orchestration examples · https://github.com/anthropics/anthropic-cookbook

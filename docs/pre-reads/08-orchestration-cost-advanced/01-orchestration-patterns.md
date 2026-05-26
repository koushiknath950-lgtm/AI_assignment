# Agent Orchestration Patterns: Parallel, Sequential, Pipeline
<!-- session: 08-orchestration-cost-advanced · estimated read: ~10 min -->

**What this covers:** The three orchestration shapes you'll reach for, when each fits, what coordination cost each adds, and the rule for choosing between them.

---

## Why orchestration

One agent handling everything is a junior engineer trying to be senior — writes the code, reviews the code, tests the code, signs off on the code. Every step happens in the same context, with the same tools, under the same prompt. Output drifts. Bugs escape review because the author is the reviewer.

Orchestration fixes this by decomposing work into roles. A research agent gathers context. An implementation agent writes code. A review agent checks the output. Each has its own context, its own tool scope, its own prompt. Each does one thing well, and the composition produces better results than one big agent could.

But orchestration has a cost: coordination. Passing state between agents, waiting for one to finish before another starts, synthesizing outputs. When the coordination cost exceeds the decomposition benefit, you're worse off than one agent.

Three shapes cover almost all useful orchestration. Learn when each fits.

---

## Sequential: conveyor belt

```
    research  →  implement  →  review
      (A1)         (A2)         (A3)
```

Agent A2 needs A1's output. Agent A3 needs A2's output. Steps run in order.

**When sequential fits:**

- Output of one step is input to the next.
- Steps have different tool needs (research is read-only; implement needs write; review is read-only).
- You want a checkpoint between steps — read the research summary before committing to an implementation direction.

**Concrete examples:**

- Bug triage: research agent gathers repro steps and related code → implementation agent writes the fix → review agent checks against the original bug.
- Feature from spec: research agent finds affected files → implementation agent applies changes → review agent checks against the spec (the Session 6 pattern).
- Migration: research agent enumerates callers → implementation agent updates them → review agent runs tests.

**The trap:** don't force work into sequential when steps are actually independent. If research could produce two independent findings that implementation doesn't depend on, that's parallel in disguise.

---

## Parallel: fan-out

```
                      ┌─→  agent A1  ─┐
                      │               │
        dispatcher  ──┼─→  agent A2  ─┼─→  synthesis
                      │               │
                      └─→  agent A3  ─┘
```

Multiple agents run independently. The parent waits for all of them, then combines results.

**When parallel fits:**

- The work truly fans out — three independent questions, five unrelated files to update, four features each needing a research summary.
- Latency matters — running three 2-minute agents in parallel beats one 6-minute sequential agent.
- Independence is real — Agent A3 genuinely doesn't need Agent A1's output.

**Concrete examples:**

- Multi-file refactor where each file's change is independent: fan-out one implementation agent per file.
- Code search across unrelated modules: fan-out research agents per module.
- Cost / quality / performance analysis of three candidate libraries: fan-out one research agent per library.
- PR review across multiple dimensions (correctness, security, performance): fan-out one review agent per dimension with different system prompts.

**The trap:** parallel multiplies token cost linearly. Three parallel agents ≈ three times the tokens. Use it when wall-clock savings justify the multiplier. Don't use it when tasks are trivially fast anyway.

**The subtler trap:** "independent" is often partially false. Agent A2 depends on something A1 learned but you didn't realize. Parallel orchestrations that produce inconsistent outputs usually have hidden dependencies you should surface.

---

## Pipeline: assembly line

```
   new inputs  →  step 1  →  step 2  →  step 3  →  output
                   (A1)       (A2)       (A3)
```

A chain of agents, each doing a fixed step, running many times on many inputs. Same shape as sequential — but you run the whole chain repeatedly as new inputs arrive.

**When pipeline fits:**

- The workflow is repeatable and you'll run it many times.
- Steps are stable (the agent roles don't change per run).
- You want the pipeline as a first-class artifact — a Plugin, a CI workflow, a scheduled job.

**Concrete examples:**

- Nightly PR review pipeline: every open PR → security agent → style agent → test-coverage agent → summary comment.
- Weekly summary pipeline (the DevLog milestone): scheduled trigger → research agent gathers entries → summary agent generates markdown → review agent checks → post to GitHub.
- Data-import pipeline: new file arrives → validation agent → transformation agent → load agent.

**The distinction:** sequential is "run this sequence once for this task." Pipeline is "this sequence is itself the artifact — we run it over and over." Pipelines usually end up in CI, schedulers, or event triggers.

**The trap:** pipelining too early. If you've only run the sequence twice, you don't know the right shape yet. Run it manually a few times, notice where friction lives, then pipeline-ify.

---

## The unit of orchestration

In every shape, the **Custom Agent** (Session 5) is the unit. Each box in the diagrams is a Custom Agent with its own system prompt and scoped tools. Orchestration is a way of composing Custom Agents; it is not a new primitive.

MCP (Session 7) is how each agent reaches external capabilities. An orchestration decides *which* agents run and in *what order*; MCP decides what each agent can *touch*.

The composition: `Plugin (distribution) → Custom Agents (roles) → MCP (tools) → Permissions (guardrails) → Orchestration (shape)`.

---

## The decision rule

Three questions decide the shape:

1. **Does step B depend on step A's output?**
   - Yes → sequential (or pipeline, if it recurs).
   - No → consider parallel.

2. **Will you run this exact sequence many times?**
   - Yes → pipeline (codify it).
   - No → one-off sequential or parallel.

3. **Does wall-clock time matter more than token cost?**
   - Yes, and tasks are independent → parallel.
   - No → sequential is cheaper and simpler.

There's a fourth question that's often the most important: **is orchestration worth it at all?** Many tasks are better served by one agent with a good prompt and the right tools. Orchestration pays off when the roles really differ (write vs review) or the fan-out is real. Otherwise, one agent wins.

---

## Coordination cost — where orchestrations go wrong

Every orchestration carries coordination cost. Common forms:

- **State-passing overhead.** Each agent needs the prior output as input; that's extra tokens, extra latency, and a surface for misunderstanding.
- **Synthesis cost.** After a fan-out, someone (usually the parent agent) has to combine results. Combining is its own work and its own source of errors.
- **Debugging difficulty.** A failure in step 3 of a 4-agent sequential flow is harder to trace than a single-agent failure.
- **Drift across agents.** Agent A read "use EF Core"; agent B reads a summary and writes "use Dapper." Context loss between agents is real.

Rule: every time you add an agent, ask whether the benefit exceeds the coordination cost. Two agents that should be one is a common anti-pattern.

---

## Over-orchestration

The most visible anti-pattern: building a four-agent pipeline to solve a task one good prompt would have handled. Signs you've over-orchestrated:

- Each agent's output is just "here's the code" or "LGTM" — they're not doing real specialized work.
- Running the orchestration takes longer than writing the code manually.
- Debugging the orchestration takes longer than debugging the code it produces.

When you see these signs, collapse. Two agents into one, or back to one agent with better tools and a better prompt.

The inverse — under-orchestration — is less visible but real. If a single agent is doing research + implementation + review in one context, you lose the benefits of role separation: reviewer bias, write/read isolation, parallel fan-out.

---

## Common mistakes

- **Forcing sequential on independent work.** If A, B, C don't depend on each other, running them in order wastes wall-clock time.
- **Parallelizing dependent work.** Running agents in parallel when B needs A's output gives you three partial results and no resolution.
- **Pipelining too early.** Don't codify a pipeline you've run twice. Run manually five times first, then pipeline.
- **Passing too much context between agents.** Each hand-off carries what's needed, not the whole prior conversation. Over-sharing defeats isolation.
- **No review agent.** Most orchestrations benefit from a final review step with read-only tools. Skipping it means implementation bugs reach you instead of the reviewer.

---

## Key Takeaways

- Three orchestration shapes cover almost all useful composition: **sequential** (dependent steps), **parallel** (independent fan-out), **pipeline** (repeatable hand-offs). The Custom Agent is the unit; MCP is how each agent reaches tools.
- Orchestration has a real coordination cost: state-passing, synthesis, debugging difficulty, cross-agent drift. Two agents that should be one is a common anti-pattern. One agent with a good prompt often beats a four-agent pipeline.
- Pick the shape by asking three questions: does step B depend on A, will you run this many times, and does wall-clock matter more than token cost. Parallel multiplies cost linearly — use only when the fan-out is real.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Agentic workflows and orchestration patterns** — canonical framing of sequential, parallel, and pipeline agents · https://www.anthropic.com/research/building-effective-agents `[verify URL]`
- **Anthropic — Claude Code sub-agents** — how sub-agents compose into orchestrated flows · https://docs.anthropic.com/en/docs/claude-code/sub-agents `[verify URL]`
- **Anthropic Cookbook — agent patterns** — runnable examples · https://github.com/anthropics/anthropic-cookbook

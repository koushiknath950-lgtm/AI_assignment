# Background and Scheduled Execution
<!-- session: 08-orchestration-cost-advanced · estimated read: ~5 min -->

**What this covers:** The four execution modes (foreground / background / scheduled / worktree), when each fits, and the safety rule for anything running unattended.

---

## The four modes

Every agent run falls into one of four modes. Most developers default to foreground and leave the other three unused — that's the main gap this pre-read closes.

- **Foreground.** You watch, approve, iterate. The agent works in your main session and blocks your attention until it finishes.
- **Background.** The agent runs while you do other work. Non-blocking. You check on it when you're ready.
- **Scheduled.** The agent runs on a cron or event trigger. Nobody invokes it in real time.
- **Worktree-isolated.** The agent works in a separate git worktree (see Pre-read 4). Usually combined with background or scheduled for maximum isolation.

Execution mode is a *choice*, not a default. Pick per task.

---

## Foreground — the default, often overused

Foreground is where your first agent interactions lived. You type, agent responds, you read, you approve the next step. Right for:

- Interactive conversations.
- Exploration where you want to see each step.
- Short tasks (under a couple of minutes).
- Anything you want to interrupt if the agent goes sideways.

Wrong for:

- Long refactors where the agent will work for 20 minutes.
- Work you don't need to watch (overnight builds, doc generation, scheduled reviews).
- Multiple tasks you could run in parallel.

The cost of overusing foreground: your attention is the rate-limiting resource. Every minute spent watching the agent is a minute not writing other code.

---

## Background — your attention back

Claude Code and Cursor both support launching agents in background mode. The agent keeps running; you keep working. You get notified when it finishes (or on progress events); you inspect the result when convenient.

When background fits:

- **Long tasks.** 10+ minute refactors, full-test-suite runs, big doc generation.
- **Independent work.** You have a plan; the agent can execute without your input.
- **Parallel agents.** You want two or three agents working on different sub-tasks while you do something else.
- **Anything you'd otherwise walk away from.** If you'd check Slack while waiting, background it.

When background doesn't fit:

- Exploratory work where each step informs the next.
- Tasks where the agent is likely to need approval mid-stream (background + frequent prompts is a bad combination).
- Very short tasks (overhead isn't worth it).

The single most important discipline: **review the background agent's output when it returns.** Don't just see "done" and merge. The whole point of moving work to background is that you weren't watching — which means the review step is where you catch issues.

---

## Scheduled — hands-off recurrence

Scheduled is background-plus-no-trigger. The agent runs on a cron, a timer, or an event. You don't start it; the schedule does.

Typical uses:

- **Nightly PR review.** Every open PR gets reviewed overnight; you see the review comments in the morning.
- **Weekly summary generation** (the DevLog milestone). Scheduled trigger → gather entries → generate summary → post or store.
- **Periodic dependency audits.** Weekly run checks for outdated packages, flags security advisories.
- **Data ingestion pipelines.** New data file → trigger → process → store.

Scheduled adds two concerns on top of background:

- **Idempotency.** If the job runs twice (scheduler glitches happen), the result should be the same. Design the agent to detect and handle re-runs.
- **Failure handling.** Nobody's watching when it runs. What happens if it fails? Does it alert? Does it retry? Does it just silently skip this week?

Scheduled jobs with no failure handling silently rot. You check on them three months later and discover the summary stopped generating six weeks ago. Wire alerting on failure.

---

## Worktree — filesystem isolation

Covered in depth in Pre-read 4. Summary: the agent works in a separate git worktree, on a different branch, with its own filesystem. Combines well with background and scheduled.

Rule of thumb: **any unattended agent should probably run in a worktree.** It contains blast radius and gives you a branch to inspect.

---

## The combinations that matter

The four modes combine:

| Mode combination | Use case |
|---|---|
| Foreground | Interactive conversation |
| Foreground + worktree | Interactive but risky — experimenting with dangerous changes |
| Background | Long, attended result — "do this, tell me when done" |
| Background + worktree | Long and risky — "refactor this, I'll review the branch" |
| Scheduled + worktree | The production pattern — recurring, isolated, reviewable |

The last combination — scheduled + worktree — is the "grown-up" execution mode. It's what you set up when the agent is doing real work on the team's behalf: the weekly summary runs, the nightly review runs, the dependency audit runs. Each one spawns a worktree, does its job, commits to a branch, opens a PR (or posts a comment), and tears down.

---

## The safety rule for unattended execution

Everything running unattended needs tighter permissions than your foreground work. The reasoning: when you're watching, you catch mistakes. When you're not, the agent has to be bounded by configuration.

Concrete rules:

- **Tool scope:** scheduled and background agents should have the narrowest tool list the job needs. Read-heavy. Write only where required.
- **Permissions:** deny list more aggressive than foreground. An unattended agent that could `git push --force` to main is a disaster waiting to happen.
- **Budget caps:** set a per-run token cap. A runaway unattended agent can burn a lot before anyone notices.
- **Timeouts:** cap wall-clock time. If the job usually finishes in 10 minutes, cut it off at 30.
- **Logging:** verbose by default. You're not watching, so the log is your audit trail.
- **Failure alerts:** route errors somewhere a human sees. Slack, email, a dashboard. Silent failures of scheduled jobs are how problems rot for months.

This is the part that separates "I ran an agent overnight" from "we run agents on production workflows." The difference is discipline, not capability.

---

## Where Plan mode (Session 1) re-enters

Plan mode matters especially for background and scheduled runs. A scheduled job that produces a **plan** first — a reviewable artifact — is far safer than one that directly writes code. The plan arrives in your PR queue or your inbox; you approve or reject; *then* execution proceeds.

This pattern is worth adopting for anything high-stakes: scheduled-job generates plan, opens PR with plan as the first commit, waits for human approval, continues. You get the benefits of unattended execution without the risks of unsupervised changes.

---

## Tooling, briefly

Exact commands and settings vary by tool and version. The current options:

- **Claude Code** — background execution modes and (evolving) scheduled invocation. Check the docs for your version.
- **Cursor** — background agents are a dedicated feature; consult Cursor's docs.
- **GitHub Actions** — for cross-tool scheduling, GitHub Actions can trigger any agent invocation as a scheduled workflow. This is the most portable approach if your agent supports CLI invocation.

For the session, you'll get hands-on with whichever your sandbox has; the principles above apply across all of them.

---

## Common mistakes

- **Foreground by default.** The main anti-pattern. If the task is >10 minutes, consider background.
- **Scheduled without failure alerting.** You'll find out 6 weeks later. Wire alerts on day one.
- **Same permissions for attended and unattended.** Tighten unattended. Always.
- **No worktree for unattended work.** Risk of collision with your active branch. Default to worktree-isolated for scheduled and long-background runs.
- **No budget cap on scheduled runs.** Runaway agent + overnight schedule + no cap = an invoice you remember.

---

## Key Takeaways

- Four execution modes — **foreground** (interactive), **background** (non-blocking), **scheduled** (cron/trigger), **worktree-isolated** (separate filesystem). Pick per task. Foreground is overused; background and worktree are underused.
- Unattended agents need tighter rules: narrower tool scope, stricter permissions, budget caps, timeouts, verbose logging, failure alerting. The discipline is what separates "agent ran overnight" from "production agent workflow."
- Scheduled + worktree is the grown-up pattern for recurring team work (nightly review, weekly summary, dependency audit). Combine with Plan mode for high-stakes jobs — generate a plan as an artifact, require human approval, *then* execute.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code background tasks** — how to run long tasks non-interactively · https://docs.anthropic.com/en/docs/claude-code/background-tasks `[verify URL]`
- **Cursor — background agents** — Cursor's analogous feature · https://docs.cursor.com/background-agents `[verify URL]`
- **GitHub Actions — scheduled workflows** — the standard way to run recurring jobs in CI · https://docs.github.com/en/actions/using-workflows/events-that-trigger-workflows#schedule

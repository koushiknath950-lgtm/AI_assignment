# Worktree-Isolated Execution: A Primer
<!-- session: 08-orchestration-cost-advanced · estimated read: ~10 min -->

**What this covers:** What a git worktree is, why running an agent inside one is the right execution mode for risky or parallel work, how to set one up, and the habits that keep worktrees clean over time.

---

## The problem worktrees solve

You're mid-task on a feature branch. You want to ask the agent to try a risky refactor — maybe rip out an old dependency, or attempt a schema migration. If it goes well, great. If it goes badly, your active branch is now a mess of half-applied changes you have to unpick manually.

The traditional fix is `git stash` + `git checkout -b experiment` + work + stash pop. It works, but it interrupts your flow and encourages you not to bother.

Worktrees remove the interruption. The agent runs in a *separate directory* checked out to a *separate branch*. Your working directory and branch are untouched. If the experiment works, you merge. If not, you delete the worktree.

The mental model: a worktree is a second copy of the repo, on a different branch, sharing the same `.git` metadata. Two (or more) branches checked out simultaneously in separate folders.

---

## What `git worktree` actually is

`git worktree` is a built-in git feature. It's been in core git for years; no extra tooling required. A quick refresher:

```
# From inside your repo:
git worktree add ../devlog-experiment -b experiment/refactor-auth

# This creates:
#   ../devlog-experiment/   <-- a full checkout on the 'experiment/refactor-auth' branch
#   and leaves your current directory untouched

# When you're done:
git worktree remove ../devlog-experiment
# Then delete the branch if you don't want it:
git branch -D experiment/refactor-auth
```

The key properties:

- Both worktrees share the same `.git` directory (efficient — no extra clone).
- Each worktree has its own branch checked out. You cannot check out the same branch in two worktrees simultaneously.
- Each worktree has its own filesystem state — its own `node_modules`, its own build output, its own `.env`.

This last property matters: agents running in a worktree cannot touch your active working directory's files. The isolation is filesystem-level.

---

## Running an agent in a worktree

The workflow is straightforward:

1. Create a worktree off `main` (or the base branch of your feature) on a new branch.
2. Point your agent/tool at that worktree's directory as its working directory.
3. Let the agent work. It edits files in the worktree only.
4. When done, review the diff from within the worktree. Merge, rebase, or discard.
5. Delete the worktree when you're satisfied.

In Claude Code, some features explicitly support worktree-isolated execution — you can ask it to spawn an agent in a worktree without leaving your main session. Check your tool's docs for the current invocation; the specifics are evolving and tool-specific.

The general pattern works with any agent: point it at a different directory, and filesystem isolation follows automatically from worktree mechanics.

---

## When to use a worktree

Worktrees pay off when:

- **The change is risky.** A deep refactor, a dependency upgrade, a migration you might abort. You want to let the agent try without risking your active branch.
- **Work is genuinely parallel.** You want the agent to do a long task while you work on something else. Running both in the same directory creates conflicts; worktrees give each its own filesystem.
- **The agent is running unattended.** Background or scheduled jobs (Pre-read 5) should run in worktrees by default so their output doesn't collide with your interactive work.
- **You want to compare approaches.** Spawn two worktrees, one per approach, let each agent implement their version, compare the diffs.

Worktrees are *not* needed for:

- Short, interactive work you're watching. The cost of spinning up a worktree isn't worth it for a 3-minute task.
- Read-only exploration. Research agents that only read files don't benefit from filesystem isolation.

---

## The benefits, concretely

A few things worktree isolation actually buys you:

**Blast radius containment.** The agent can't overwrite your in-flight changes. If you're mid-feature with 40 lines of WIP, a worktree-isolated agent won't touch them.

**Parallelism without conflict.** Two agents can run simultaneously in separate worktrees. Each has its own files, its own builds, its own test runs. No lock contention, no "who wrote last wins."

**Easy abort.** Bad experiment? `git worktree remove` and the branch. Five seconds. No reverts to craft, no stash to dig out.

**Reviewable artifact.** The worktree's branch is a clean record of what the agent did. You review the diff as a normal PR, which is how review should work anyway.

---

## The gotchas

### Tooling that assumes one working directory

Some tools (linters, watchers, IDE integrations) assume there's a single project directory. Running two worktrees can cause two file watchers to fight, or two language servers to collide on a shared cache. The fix is usually configuration per worktree — give each its own `node_modules`, its own local cache.

### Dependencies and environments

Each worktree has its own `node_modules` (or `vendor/`, or `venv/`). You pay the install cost twice. Consider lockfile-sharing strategies (`pnpm` with a shared store, `uv`, etc.) if this becomes painful.

### Env vars and secrets

Your `.env` likely isn't copied into the new worktree — it's gitignored and lives only in your primary checkout. The agent running in the worktree won't see it. Usually the right fix: copy the file in, or use a secrets manager the agent can reach.

### Database state

If your app uses a local database, both worktrees point at the same DB by default. A schema migration in one worktree will affect the other. For migration experiments, point the worktree at a *separate* database (a different connection string via env var).

### Cleanup discipline

Worktrees accumulate. A worktree you forgot about is silently pinning a branch and eating disk. `git worktree list` shows you all active worktrees; `git worktree prune` removes references to deleted ones. Add a habit of reviewing weekly.

---

## Worktree + background + scheduled

Worktrees compose with the execution modes in the next pre-read:

- **Worktree + background** — the realistic production pattern. A long refactor runs in a worktree in the background while you keep working. The agent's output is isolated; your flow is uninterrupted.
- **Worktree + scheduled** — the weekly-summary milestone runs in a worktree that spawns on a schedule, does its job, commits to a branch, opens a PR, and tears itself down.
- **Worktree alone** — interactive, but isolated. You're watching, but the agent's effects are contained.

Each combination has different safety/productivity trade-offs. Scheduled + worktree is the gold standard for any agent that should never touch your active work.

---

## A practical checklist

Before firing up an agent in a worktree:

- [ ] Branch named clearly (`experiment/`, `agent/`, `feature/` prefix as your team uses).
- [ ] Starting from a clean base branch — not mid-rebase, not mid-conflict.
- [ ] Env vars or secrets in place if the agent needs them.
- [ ] Database / other stateful resource isolated (or intentionally shared — you decided).
- [ ] Permission config inherited (the worktree likely shares `.claude/settings.json`, which is usually what you want).
- [ ] Know how you'll review — diff against `main`? Open a draft PR?
- [ ] Know how you'll clean up — `git worktree remove`, branch delete, or keep.

---

## Common mistakes

- **Running risky refactors in your active branch.** The whole point of worktrees is to avoid this. If you catch yourself `git stash`-ing before asking the agent for something big, spin a worktree instead.
- **Forgetting to clean up.** Worktrees you never delete become a graveyard. Weekly prune habit.
- **Assuming env / secrets travel.** They don't. Copy what's needed.
- **Running schema migrations against your main DB from a worktree.** Point the worktree at a scratch DB, or you've negated the isolation.
- **Spawning a worktree for a 2-minute task.** Setup overhead exceeds the benefit. Keep worktrees for work that's risky, long, or parallel.

---

## Key Takeaways

- A git worktree is a second checkout of the repo on a different branch, with its own filesystem state. Running an agent in a worktree isolates its changes from your active working directory — the right mode for risky, long-running, or parallel work.
- Use worktrees for **risky changes** (deep refactors, migrations), **parallel work** (you work while agent works), **unattended agents** (background, scheduled), or **approach comparisons** (two worktrees, two versions, diff).
- Cleanup matters: `git worktree list` to see what's active, `git worktree remove` / `prune` to tidy up. Forgotten worktrees pin branches and eat disk. Match the mode to the task — interactive short work doesn't need a worktree.

---

## External References

> These links are supplementary — not required reading before the session.

- **Pro Git — `git worktree`** — canonical reference on worktrees · https://git-scm.com/docs/git-worktree
- **Anthropic — Claude Code background and worktree execution** — isolation modes in Claude Code · https://docs.anthropic.com/en/docs/claude-code/background-tasks `[verify URL]`

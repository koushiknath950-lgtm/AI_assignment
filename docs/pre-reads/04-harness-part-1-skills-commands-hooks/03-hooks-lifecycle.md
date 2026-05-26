# Hooks: Lifecycle Events and Exit-Code Semantics
<!-- session: 04-harness-part-1-skills-commands-hooks · estimated read: ~10 min -->

**What this covers:** What a Hook is, the lifecycle events available, how exit codes decide whether an operation proceeds, how to debug a silently-failing Hook, and why "tell the model to always do X" is not a substitute for a Hook.

---

## What a Hook is

A Hook is a shell command the **harness** runs at a defined lifecycle event. It's not agent instructions. It's not memory. It's not a preference. The harness executes it outside the agent's control — whether the agent wants it to or not.

Three properties matter:

- **Harness-executed, not agent-executed.** The agent doesn't decide whether a Hook runs. The tool runtime does.
- **Triggered by an event, not by chat content.** "About to call a tool," "session started," "just finished a Bash command" — these are the triggers, not your prompt text.
- **Configured in settings, not in markdown.** Hooks are registered in `.claude/settings.json` (project) or `~/.claude/settings.json` (user). A Skill or Command can't substitute.

The mental model: a Hook is the seatbelt. It clicks in automatically. The agent can't unbuckle it.

---

## When a Hook is the right primitive

Use a Hook when you need:

- **Enforcement.** Something that *must* run, regardless of what the agent or developer wants. "Block commits that contain API keys." "Always run formatter before committing."
- **Automation at a lifecycle event.** Something that should happen at session start, after every tool call, or before compaction. Not in response to a user request.
- **A safety guardrail.** Protection against a failure mode the agent itself might not notice.

Typical candidates:

- Pre-commit guardrails — block commits containing secrets, missing migrations, or forbidden patterns.
- Auto-format — run `dotnet format` or `prettier` after any file write.
- Telemetry — log every tool call to a local file so you can audit after the session.
- Session-start — print `AGENT.md` summary, or warn if the repo has uncommitted changes.
- Compact-boundary — snapshot the conversation before compaction so you can recover if the summary drops something.

If the workflow needs *judgment* (when is this appropriate? what's the best approach?), use a Skill. If it's *always the same shell command at the same moment*, use a Hook.

---

## Lifecycle events

Claude Code exposes several hook points. Exact names and availability vary across versions — verify against the docs for your tool version — but the common categories are:

- **`PreToolUse`** — fires before a tool call. Can inspect the tool name and arguments; can block the call by exiting non-zero.
- **`PostToolUse`** — fires after a tool call completes. Sees the result.
- **`UserPromptSubmit`** — fires when the user submits a prompt. Can inspect or modify input, or refuse to proceed.
- **`SessionStart`** — fires at session start. Good for setup, environment checks, printing `AGENT.md` summary.
- **`Stop`** — fires when the agent stops responding. Good for post-session cleanup or telemetry flush.
- **`PreCompact` / `PostCompact`** — fire around compaction events. Useful for snapshotting state before the summarizer runs.

Each event has a specific payload the shell command receives (often via stdin as JSON or as environment variables). Read the docs for your tool to see the exact shape.

---

## Exit-code semantics

The single most important thing to understand about Hooks: the exit code controls whether the operation proceeds.

- **Exit 0 (success)** — the operation continues.
- **Exit non-zero (failure)** — for blocking hook types (typically `PreToolUse`, `UserPromptSubmit`), the operation is *blocked*. For non-blocking hooks, the failure is logged and the operation proceeds.

This is a hard rule. `exit 1` in a `PreToolUse` hook that inspects `git commit` commands will stop the commit. `exit 1` in a `PostToolUse` hook won't unwind the tool call — it can only log that something went wrong.

A practical pattern for a commit-guardrail Hook:

```bash
#!/usr/bin/env bash
# .claude/hooks/block-secrets.sh
# Blocks commits containing likely secrets.

input=$(cat)  # JSON payload on stdin
command=$(echo "$input" | jq -r '.tool_input.command // ""')

if ! echo "$command" | grep -qE '^git commit'; then
  exit 0  # not a commit, allow
fi

staged=$(git diff --cached)
if echo "$staged" | grep -qE '(AKIA[0-9A-Z]{16}|sk-[a-zA-Z0-9]{20,})'; then
  echo "Blocked: likely secret in staged diff" >&2
  exit 1  # block the commit
fi

exit 0  # allow
```

Registered in `.claude/settings.json`:

```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Bash",
        "hooks": [{ "type": "command", "command": ".claude/hooks/block-secrets.sh" }]
      }
    ]
  }
}
```

The exact JSON shape varies by tool version. The mechanics — shell command, exit code, JSON payload — are the stable part.

---

## Why Hooks, not memory or preferences

A common confusion: "I told Claude to always format the code after writing it. Why doesn't it do it?" The answer: instructions to the agent are best-effort. The agent might forget, might decide the instruction doesn't apply, might skip it under time pressure. Memory and preferences improve the odds, but don't guarantee.

A Hook is a guarantee. If you register `PostToolUse` on file edits with a formatter command, the formatter runs every time. No judgment, no forgetting, no drift.

Rule of thumb: if you catch yourself saying "from now on, always do X when Y happens," that's a Hook request, not a memory request. The harness enforces; the agent tries.

---

## Debugging silent failures

The most common Hook failure mode is invisible: the Hook ran, failed, and nobody noticed. Three habits prevent this:

**1. Log everything.** A simple `tee` at the top of the script:

```bash
exec > >(tee -a .claude/logs/hooks.log) 2>&1
echo "--- $(date -Iseconds) $0 ---"
```

Now every Hook invocation is appended to a log you can tail.

**2. Echo the exit decision.** Before every `exit`, echo why.

```bash
echo "Blocking: found secret pattern" >&2
exit 1
```

**3. Test the script standalone.** A Hook that works when you run it manually but fails in the harness almost always has an environment issue — `PATH`, working directory, or missing JSON parser. Reproduce it by piping a sample JSON payload into the script.

---

## Common mistakes

- **Non-executable script.** `chmod +x` the shell script. Windows/WSL combos are a frequent source of this.
- **Wrong exit code for the intent.** A Hook that means "warn" but exits 1 will block the operation. Warn → exit 0 and log to stderr.
- **Assuming the Hook sees your shell environment.** The harness may run the Hook with a minimal environment. Source what you need explicitly.
- **Hooks that call the agent.** Don't. Hooks are imperative automation — keep them fast and deterministic.
- **Personal-scope Hooks for team-wide guardrails.** A secrets blocker in your personal scope protects you, not your teammates. Team guardrails live in project scope.

---

## Key Takeaways

- Hooks are shell commands the harness runs at lifecycle events — `PreToolUse`, `PostToolUse`, `SessionStart`, and others. Registered in `settings.json`, not in markdown. Memory and preferences cannot substitute.
- Exit-code semantics are the contract: exit 0 allows, non-zero blocks (for blocking event types). Write the script so every exit path is intentional and logged.
- Silent failure is the default failure mode. Log every invocation to a file you check; echo why you're blocking before you exit. Team guardrails belong in project scope, not personal scope.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code hooks** — lifecycle events, configuration, and exit-code semantics · https://docs.anthropic.com/en/docs/claude-code/hooks `[verify URL]`
- **Anthropic — Claude Code settings.json reference** — how hooks are registered · https://docs.anthropic.com/en/docs/claude-code/settings `[verify URL]`
- **Pro Git — Customizing Git hooks** — parallel mental model for lifecycle hooks · https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks

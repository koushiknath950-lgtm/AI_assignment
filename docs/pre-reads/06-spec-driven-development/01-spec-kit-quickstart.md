# Spec-kit Quickstart + Slash-Command Reference
<!-- session: 06-spec-driven-development · estimated read: ~15 min -->

**What this covers:** What Spec-kit is, how to install it, the four-command flow (`/specify` → `/plan` → `/tasks` → `/implement`), what each command produces, and the conventions that make the artifacts reviewable.

---

## What Spec-kit is

Spec-kit is a set of slash commands that turn "describe a feature in a prompt" into "write a spec, decompose it, implement against it, review against it." The artifacts live in your repo — one per step — so the work is reviewable, versionable, and reusable.

Two properties matter:

- **Artifact-first.** Every step leaves a file behind. The spec, the plan, the task list — all committed to the repo alongside the code they produce.
- **Command-driven.** You don't read a manual and follow it. You invoke a slash command and the agent walks you through the step.

The mental model: Spec-kit is a structured conversation with the agent that leaves an artifact behind, instead of a chat that vanishes when the session ends.

---

## Install

Spec-kit installs into your tool of choice (Claude Code, Cursor, or similar) as a set of slash commands and Skills. The canonical install path:

```
# One-time usage (no persistent install)
# Requires uv: https://docs.astral.sh/uv/
uvx --from git+https://github.com/github/spec-kit.git specify init .

# Or, persistent install (recommended)
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
specify init .
```

Windows PowerShell users can force script type when initializing:

```
uvx --from git+https://github.com/github/spec-kit.git specify init . --script ps
```

If you hit a Windows encoding crash (`UnicodeEncodeError` with `cp1252`), set UTF-8 env vars first:

```powershell
$env:PYTHONUTF8 = "1"
$env:PYTHONIOENCODING = "utf-8"
$env:NO_COLOR = "1"
uvx --from git+https://github.com/github/spec-kit.git specify init . --script ps
```

After install, the commands appear as `/specify`, `/plan`, `/tasks`, `/implement` in your tool's slash menu, and a `specs/` folder is created in the repo. Commit it.

Exact install steps vary by tool and Spec-kit version. Check the repo README before the session — if the install differs, use the README.

---

## The four-command flow

The core discipline is four commands, run in order, one feature at a time. Each command produces an artifact and teeds up the next.

### 1. `/specify` — the WHAT

`/specify` is where you describe the problem, not the solution. You invoke it with a one-paragraph brief of what you want; the command walks you through producing a `specs/<feature>.md` file with these sections:

- **Problem statement** — what are we solving, for whom, and why now.
- **Non-goals** — what we're *not* doing. Often more useful than the goals.
- **Acceptance criteria** — concrete, testable statements that say "this is done."
- **Constraints** — stack, compatibility, deadline, budget.
- **Out-of-scope** — adjacent work we're deferring.
- **Open questions** — the things we haven't decided yet.

The spec is short. Every section is a few lines, not a wall of prose. If you're writing essays, you're doing it wrong.

A typical invocation:

```
/specify Add a weekly-summary feature to DevLog. Given a date range,
fetch the user's entries, produce a markdown summary grouped by tag,
surface it in the UI under /summary.
```

The command iterates with you — asks clarifying questions, fills the sections, offers edits — until the spec is committable.

### 2. `/plan` — the HOW

Once the spec is signed off, `/plan` turns the WHAT into a HOW. It reads your spec and produces a `specs/<feature>.plan.md` outlining:

- The architectural approach (where does this live in the codebase?).
- The module/file changes required.
- The sequencing — what has to land before what.
- The risk and rollback considerations.

`/plan` is where `AGENT.md` earns its keep. The agent reads your conventions, your stack, your directory layout — then proposes a plan that fits. You review the plan before accepting. If it wants to introduce a new library, violate a convention, or skip a module the feature touches, you catch it here.

### 3. `/tasks` — decompose into agent-sized units

With a plan in hand, `/tasks` generates `specs/<feature>.tasks.md` — a numbered list of tasks that are each small enough for the agent to execute cleanly. A good task has:

- One deliverable (one file or one small set of related files).
- Bounded context (the agent doesn't need to read half the repo).
- Clear acceptance (the task is "done" when these assertions hold).

Rule of thumb: if a task touches more than ~5 files or requires two unrelated areas of knowledge, split it. `/tasks` gets this right most of the time; when it doesn't, push back on the decomposition before accepting.

Tasks are numbered and ordered. The order matters: foundational types first, then implementation, then wiring, then tests.

### 4. `/implement` — drive execution

`/implement` executes the task list. It takes one task at a time, implements it, and reports back. You can run tasks one by one (recommended for anything non-trivial) or run the whole list in sequence.

The key discipline during `/implement`:

- Review each task's output as it completes. Don't batch-review at the end.
- If output drifts from the spec, *refine the spec*, not the code. The spec is the source of truth.
- Use Session 5's review Custom Agent to check implementation against the spec after each task or batch.

---

## Artifacts in the repo

After a full flow, you have three files committed:

```
specs/
└── weekly-summary/
    ├── weekly-summary.md          # the spec (WHAT)
    ├── weekly-summary.plan.md     # the plan (HOW)
    └── weekly-summary.tasks.md    # the task list (STEPS)
```

The exact path convention varies by version. The shape — one folder per feature, three artifacts inside — is the pattern.

These files are PR artifacts. Reviewers read the spec alongside the code. When the code and the spec disagree, one of them is wrong — and you discover it in review, not in prod.

---

## Conventions that keep Spec-kit useful

A few practices separate teams that adopt Spec-kit from teams that abandon it after a month:

- **One spec per ticket, not one spec per quarter.** A spec that tries to capture "the whole feature" is a design doc; use OpenSpec or BMAD for that.
- **Non-goals beat goals.** The goals are usually obvious; the non-goals are the interesting information. "We will not support offline mode. We will not handle >10k entries per summary." These prevent scope creep and hallucinated features.
- **Acceptance criteria in testable form.** "The endpoint returns markdown" is weak. "GET /summary?from=2026-04-01&to=2026-04-07 returns 200 with `Content-Type: text/markdown` and a body containing one H2 heading per tag group" is strong.
- **Open questions are first-class.** If you don't know something, write it in open questions. Don't let the agent fill the gap with invention.

---

## When you'd use Spec-kit (and when you wouldn't)

Spec-kit is for work that benefits from a contract: multi-file changes, new behavior, ambiguous requirements, work you want to review against something more specific than "feels right."

Skip Spec-kit for: one-line bug fixes, rename refactors, obvious tweaks. Over-specification is waste; the spec-ready checklist (Pre-read 4) is how you decide.

The rough ratio for most teams: maybe 30–40% of backlog items warrant a spec. The rest don't.

---

## Integration with the other harness primitives

Spec-kit composes with everything from earlier sessions:

- `AGENT.md` (Session 3) — `/plan` reads it for conventions.
- The tag-inference prompt (Session 2) — referenced in specs that touch tagging.
- The review Custom Agent (Session 5) — reviews implementation *against the spec*, not against vibes.
- Permissions (Session 5) — still apply during `/implement`; the spec doesn't override them.
- Hooks (Session 4) — can enforce "every PR must reference a spec" if you want that level of rigor.

Spec-kit doesn't replace any of this. It's the load-bearing artifact the other primitives orient around.

---

## Common mistakes

- **Treating `/specify` as a prompt.** It's not. The output is a spec — a contract, not a request.
- **Skipping `/plan` because "I know how I'd build it."** You might; the agent might not. `/plan` surfaces the disagreement before implementation.
- **Running `/implement` on the whole task list unattended.** Works for small features. For anything larger, run tasks one at a time and review as you go.
- **Not versioning specs.** When requirements change, update the spec and bump the version in-file. Don't silently mutate.

---

## Key Takeaways

- Spec-kit is a four-command flow — `/specify` → `/plan` → `/tasks` → `/implement` — that produces reviewable artifacts (`.md`, `.plan.md`, `.tasks.md`) committed to the repo.
- Specs are short, testable contracts. Non-goals, acceptance criteria in concrete form, and explicit open questions prevent the agent from inventing requirements.
- Spec-kit composes with `AGENT.md`, your prompt library, the review Custom Agent, and Permissions. The spec is the source of truth; if implementation drifts, update the spec deliberately — don't let the code overwrite it.

---

## External References

> These links are supplementary — not required reading before the session.

- **GitHub — Spec-kit repository** — official repo, install instructions, slash-command reference · https://github.com/github/spec-kit `[verify URL]`
- **Spec-kit README** — quickstart and command flow · https://github.com/github/spec-kit/blob/main/README.md `[verify URL]`
- **Anthropic — Claude Code slash commands** — how Spec-kit's commands integrate with Claude Code · https://docs.anthropic.com/en/docs/claude-code/slash-commands `[verify URL]`

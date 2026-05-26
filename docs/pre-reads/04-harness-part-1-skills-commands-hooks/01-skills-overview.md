# Skills: Overview and Authoring Format
<!-- session: 04-harness-part-1-skills-commands-hooks · estimated read: ~10 min -->

**What this covers:** What a Skill is, how the agent decides to load one, the file structure of a well-formed Skill, and how to write a `description` field that the agent will actually match on.

---

## What a Skill is

A Skill is a packaged instruction set the agent loads *when it's relevant*. You don't run a Skill. You don't call it by name from chat. The agent reads your request, scans the Skills available in scope, and decides whether one of them is likely to help. If so, it loads the Skill into context and follows its instructions.

Two properties matter:

- **Triggered by relevance, not by keystroke.** The agent matches your request against the Skill's `description` and loads it if the match is strong. You can also mention a Skill by name to force-load it, but that's the exception.
- **Progressive disclosure.** The agent doesn't load every Skill every turn. It loads them on demand, which keeps context small and cost low. A project can have fifty Skills; a single session might trigger two.

The mental model: Skills are playbooks on a shelf. The agent pulls one down when the topic comes up. When the topic changes, that playbook goes back on the shelf.

---

## When a Skill is the right primitive

Use a Skill when the workflow has these three properties:

- **Recurring** — something the team (or you) does more than once a month.
- **Structured** — has steps, checklists, or a specific output shape. Not a one-liner.
- **Triggered by context** — you want the agent to reach for it automatically when the topic comes up, not wait for you to invoke it.

Typical candidates:

- "When writing a migration, follow our migration format from `AGENT.md`, add an `Up` and `Down`, and name it `<yyyyMMdd>_<snake_case>`."
- "When opening a PR, use our PR template: Summary, Test Plan, Rollback, Risk."
- "When triaging a bug report, follow the repro-first checklist in `docs/triage.md`."
- "When writing an ADR, use the template in `docs/adr/_template.md` and number it sequentially."

If the workflow is a single keystroke and you want to trigger it by typing, that's a Command, not a Skill (covered in the next pre-read).

---

## File structure

A Skill is a folder with at minimum one markdown file. The canonical shape:

```
.claude/skills/<skill-name>/
├── SKILL.md           # The Skill itself — frontmatter + instructions
├── scripts/           # Optional: shell scripts the Skill can invoke
└── templates/         # Optional: files the Skill references
```

The `SKILL.md` file has YAML frontmatter plus the instruction body:

```markdown
---
name: write-migration
description: >
  Use when the user asks to write, create, or scaffold a database migration.
  Produces an EF Core migration with Up/Down methods, named per our convention,
  and registers it in the Infrastructure project. Use whenever the task involves
  changing the database schema.
---

# Write Migration Skill

## When this applies
- User asks to "add a migration", "update the schema", or introduces a new entity.
- Task involves adding, removing, or modifying a column, table, index, or FK.

## Steps
1. Read `AGENT.md` for the migration naming convention and directory.
2. Run `dotnet ef migrations add <Name> --project src/Infrastructure`.
3. Open the generated migration and verify both `Up` and `Down` are complete.
4. Check the snapshot file is updated.
5. Add a one-line comment at the top of the migration explaining *why*.

## Output shape
Return a unified diff against the Infrastructure project only. Do not
apply the migration — leave that to the developer.
```

The key pieces:

- **`name`** — kebab-case, unique within the scope. The agent uses this as a stable identifier.
- **`description`** — the match key. More on this below.
- **Body** — the actual playbook. Write it like you'd brief a new teammate who has 90 seconds to deliver.

---

## The `description` field is load-bearing

Of every field in a Skill, `description` is the one that decides whether your Skill gets used. The agent matches your request against it. A vague description means the Skill never loads — it sits on the shelf unused forever.

Two descriptions for the same Skill:

**Weak:**

> "Helps with migrations."

**Strong:**

> "Use when the user asks to write, create, or scaffold a database migration. Produces an EF Core migration with Up/Down methods, named per our convention, and registers it in the Infrastructure project. Use whenever the task involves changing the database schema."

What the strong version does right:

- Starts with "Use when…" — explicit trigger framing.
- Names the verbs the user might use: "write, create, or scaffold."
- States the output: "EF Core migration with Up/Down methods."
- Names the stack: "EF Core," "Infrastructure project."
- Ends with a second trigger clause: "Use whenever the task involves changing the database schema."

Write descriptions like you're writing a search query. The agent is doing a match — give it the keywords.

A practical test: read only the description. Could you tell what the Skill does and when to use it? If not, rewrite.

---

## Scope

Skills live in two places:

- **Personal scope** — `~/.claude/skills/` — travels with you across all projects. For personal cadences ("how I write my own PR descriptions").
- **Project scope** — `.claude/skills/` in the repo — shared with the team, committed, reviewed. For team workflows ("how *we* write migrations").

The default should be project scope for anything a teammate would benefit from. Personal scope is for actual personal habits.

---

## Skills vs the other primitives

Three quick disambiguations:

- **Skill vs Command** — a Skill is agent-triggered by context; a Command is developer-triggered by keystroke (`/command-name`). If you want to type a slash and go, it's a Command. If you want the agent to notice the topic and reach for the playbook, it's a Skill.
- **Skill vs Hook** — a Skill is agent-readable instructions; a Hook is a shell command the harness runs at a lifecycle event. A Skill can't *enforce* anything — if the agent decides not to use it, it doesn't run. A Hook always runs.
- **Skill vs `AGENT.md`** — `AGENT.md` is always loaded. A Skill is loaded on demand. Put always-relevant rules in `AGENT.md`; put task-specific playbooks in Skills.

---

## Common mistakes

- **Skill as catch-all.** One 2,000-line `SKILL.md` covering "everything about our project." The agent loads the whole thing when any topic matches. Split it.
- **No `when this applies` guidance inside the body.** The description gets you loaded; the body's first lines keep the agent on track. Without a short "apply when…" paragraph, the agent can misfire.
- **Instructions that assume always-available context.** A Skill is loaded fresh each session. Don't reference "as we discussed earlier" — it didn't.

---

## Key Takeaways

- Skills are agent-loaded playbooks, triggered by the `description` field matching the user's request. They're for recurring, structured workflows you want the agent to reach for on its own.
- The `description` is the single most load-bearing field — write it like a search query with explicit "use when…" framing and named verbs. A vague description means the Skill never loads.
- Project scope (`.claude/skills/`) for team-shared Skills; personal scope (`~/.claude/skills/`) for personal cadences. Default to project scope for anything a teammate would benefit from.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code Skills** — official authoring format, frontmatter, and discovery semantics · https://docs.anthropic.com/en/docs/claude-code/skills `[verify URL]`
- **Claude Code Skills repo (community examples)** — runnable skills to learn from · https://github.com/anthropics/claude-code `[verify URL]`
- **Anthropic — Prompt library** — description-field writing style translates directly to Skill descriptions · https://docs.anthropic.com/en/prompt-library/library

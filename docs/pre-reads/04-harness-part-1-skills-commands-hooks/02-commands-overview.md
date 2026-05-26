# Commands: Overview
<!-- session: 04-harness-part-1-skills-commands-hooks · estimated read: ~5 min -->

**What this covers:** What a Command is, the tasks it fits best, the file format, and the one-line rule that separates Commands from Skills.

---

## What a Command is

A Command is a developer-invoked shortcut. You type `/command-name` in the chat and the harness expands it into a pre-authored prompt. Commands are keystroke-sized, deterministic, and instant — no matching, no ambiguity, no "did the agent decide to use it?" You pressed the key, the prompt ran.

The mental model: a Command is a snippet you'd otherwise paste from a notes doc, promoted to a first-class shortcut.

---

## When a Command is the right primitive

Use a Command when the task has these three properties:

- **You trigger it deliberately** — not the agent deciding based on context.
- **It's short** — the prompt fits in a few lines, or takes a small argument and expands into a few lines.
- **It runs often** — daily, or several times a week.

Typical candidates:

- `/review-diff` — review the currently staged diff against a rubric.
- `/explain-this-file` — explain the file currently open at a senior-engineer level.
- `/write-tests` — write unit tests for the selected code using our test conventions.
- `/new-entry` — scaffold a DevLog entry with today's date and empty tags.
- `/release-notes` — generate release notes from commit messages since the last tag.

If you find yourself typing the same paragraph into the chat three mornings in a row, you've found a Command.

---

## File format

A Command is a markdown file inside the Commands folder. In Claude Code the path is `.claude/commands/<name>.md` (project scope) or `~/.claude/commands/<name>.md` (personal scope). The file name becomes the slash invocation — `new-entry.md` is invoked as `/new-entry`.

A minimal example:

```markdown
---
description: Scaffold a new DevLog entry with today's date and empty tags.
---

Create a new file at `content/entries/$(date +%Y-%m-%d)-untitled.md` with this
structure:

```
---
date: YYYY-MM-DD
tags: []
---

# 

(write here)
```

Replace `YYYY-MM-DD` with today's date. Leave the title blank. Open the file.
```

The file is short. Commands are meant to be short. If your Command is pushing past ~100 lines of body, it's asking to be a Skill.

---

## Commands can take arguments

Commands often accept a short argument — a file path, a symbol name, a search term. The invocation is `/command-name arg-here` and the argument is available inside the Command body for substitution.

```markdown
---
description: Explain the file at the given path at a senior-engineer level.
---

Read the file at `$ARGUMENT`. Explain:

1. Its purpose — what does it do and where does it fit?
2. Its interface — what does it expose to callers?
3. Any non-obvious behavior or constraint.

Keep the explanation under 250 words.
```

Check your tool's docs for the exact argument syntax — `$ARGUMENT`, `{{arg}}`, or positional — because it varies across tools.

---

## Commands can invoke or reference Skills

A useful pattern: `/review-diff` runs a Command that *references* your review Skill. The Command handles the trigger and the argument; the Skill holds the detailed rubric. That keeps the Command short and the rubric reusable.

---

## The rule that separates Commands from Skills

Ask one question: *who triggers it?*

- Developer triggers by typing → Command.
- Agent triggers by context → Skill.

The corollary: if both fit, start with a Command. Commands are simpler to author, faster to iterate, and easier to delete when they don't earn their keep. Promote to a Skill only when the Command keeps growing, the trigger keeps getting vaguer, or you realize you want the agent to reach for it without you asking.

---

## Scope

Same as Skills: project scope (`.claude/commands/`) for team shortcuts, personal scope (`~/.claude/commands/`) for personal ones. If three teammates would type the same Command tomorrow, it's project scope.

---

## Common mistakes

- **Commands that should be Skills.** A Command growing past 100 lines or needing the agent to "figure out when" is asking to be a Skill.
- **Commands that should be scripts.** If the body is purely "run this shell command," it might belong in your package scripts or a git alias, not a Command.
- **Vague descriptions.** Even though the trigger is keystroke-based, the description shows up in `/help` and similar — write it so a teammate understands what the Command does.

---

## Key Takeaways

- Commands are developer-invoked shortcuts — short, deterministic, daily-use. You trigger them with a slash; the agent doesn't decide when to run them.
- Use Commands for tasks under ~100 lines of prompt where *you* know exactly when you want them to run. Use Skills when the agent should reach for the playbook based on context.
- When both fit, start as a Command; promote to a Skill only if it grows. Project scope beats personal scope for anything a teammate would benefit from.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code slash commands** — built-in and custom command authoring · https://docs.anthropic.com/en/docs/claude-code/slash-commands `[verify URL]`
- **Cursor — Custom commands** — analogous concept in Cursor · https://docs.cursor.com/features/commands `[verify URL]`

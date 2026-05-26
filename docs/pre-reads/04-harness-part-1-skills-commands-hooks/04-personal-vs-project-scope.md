# Personal vs Project Scope: Conventions
<!-- session: 04-harness-part-1-skills-commands-hooks · estimated read: ~5 min -->

**What this covers:** Where personal-scope and project-scope files live, the rule that decides which one your new Skill / Command / Hook belongs in, and the hoarding anti-pattern that keeps team primitives from ever shipping.

---

## The two locations

Every harness primitive — Skill, Command, Hook, settings — lives in one of two places:

- **Personal scope** — under your home directory (`~/.claude/`). Travels with you across every project you open on this machine. Not visible to teammates. Not committed to any repo.
- **Project scope** — inside the repo (`.claude/` at the root). Committed to git, visible to everyone on the team, reviewed through normal PR flow.

Most tools merge the two at session start. If a Command exists in both scopes with the same name, project scope typically wins (check your tool's precedence rules — this can vary).

---

## The rule

Ask one question: *would my teammate benefit from this?*

- Yes → project scope.
- No → personal scope.

That's it. The rule applies to Skills, Commands, and Hooks identically.

A few concrete examples:

| Primitive | Scope | Why |
|---|---|---|
| `/review-diff` Command applying the team's review rubric | Project | Whole team uses the same rubric |
| `/morning` Command that lists *your* open tickets and PRs | Personal | Only you own those tickets |
| Pre-commit Hook that blocks secrets | Project | Every teammate should have this |
| Session-start Hook that prints *your* favorite greeting | Personal | Personal taste |
| `write-migration` Skill with the team's EF Core conventions | Project | Team uses the conventions |
| Skill that reformats draft emails in your personal style | Personal | Your style, not the team's |

When in doubt, default to project scope. If the Skill or Command turns out to be personal, you can always move it out — but hoarding in personal scope has a cost (see below).

---

## Why Hooks especially want project scope

Hooks are the strongest case for project scope. A team-wide guardrail that only runs on *your* laptop isn't a guardrail — it's a personal habit. If your secrets-blocker is in `~/.claude/`, your teammates can still commit secrets. The guardrail has to live in the repo to protect the team.

Corollary: if the Hook *is* genuinely personal (e.g., a logging Hook that writes to a path only on your machine), personal scope is correct. The test is whether the behavior needs to be uniform across the team.

---

## The hoarding anti-pattern

The most common failure mode with scope: developers keep Skills and Commands in personal scope "until they're polished." The problem is that "polished" never arrives — the Skill stays personal forever, and the team never benefits.

Two concrete outcomes when you commit to project scope early instead:

- **Teammates improve it.** A rough first draft in project scope gets a better `description` from a teammate on day three. Left in personal scope, it stays rough forever.
- **Teammates notice its absence.** A project-scoped Skill that's missing the thing everyone needs gets flagged. A personal-scope Skill only gets critique from you.

Rule of thumb: if you've used a personal-scope Skill or Command more than once this week, promote it. Not when it's perfect — now.

---

## Onboarding teammates

A well-populated `.claude/` folder is onboarding. A new teammate clones the repo and inherits:

- The team's Skills (so the agent does the right thing when they're writing a migration).
- The team's Commands (so `/review-diff` works from day one).
- The team's Hooks (so they can't commit secrets).
- The team's `AGENT.md` and `settings.json` (so Claude Code knows the stack).

Compare that to the alternative: Slack-pasting your personal scope files to the new hire and hoping they set them up correctly. One of these two approaches scales; the other doesn't.

---

## What goes where inside `.claude/`

The folder shape is consistent:

```
.claude/
├── skills/
│   └── <name>/SKILL.md
├── commands/
│   └── <name>.md
├── hooks/
│   └── <name>.sh               # shell scripts called by hooks config
├── settings.json               # hooks registration, permissions, model config
├── settings.local.json         # per-developer overrides (gitignored)
└── README.md                   # explains why each primitive exists
```

The `settings.local.json` pattern is useful: it lets a teammate override project settings locally (e.g., pointing a Hook at their own log path) without mutating the committed file. Gitignore it.

A `.claude/README.md` is worth the five minutes it takes to write — future teammates reading the folder shouldn't have to reverse-engineer intent.

---

## Key Takeaways

- Project scope (`.claude/` in the repo) is for team-shared primitives; personal scope (`~/.claude/`) is for your own habits. The decision rule is "would my teammate benefit?" — if yes, project scope.
- Hooks especially belong in project scope — a guardrail only on your laptop isn't a team guardrail. Team-wide enforcement requires a committed, repo-resident Hook.
- Hoarding Skills and Commands in personal scope "until polished" is the common anti-pattern. Promote to project scope early — teammates improve rough drafts; perfect-in-private drafts never ship.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code memory and scope** — personal vs project file locations · https://docs.anthropic.com/en/docs/claude-code/memory
- **Anthropic — Claude Code settings hierarchy** — how user, project, and local settings merge · https://docs.anthropic.com/en/docs/claude-code/settings `[verify URL]`

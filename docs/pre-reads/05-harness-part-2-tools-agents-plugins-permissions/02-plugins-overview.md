# Plugins: Overview and Packaging Format
<!-- session: 05-harness-part-2-tools-agents-plugins-permissions · estimated read: ~10 min -->

**What this covers:** What a Plugin is, why it's the unit of distribution for your harness work, the packaging format (manifest + contents), and the discipline that separates a shippable Plugin from a scratch pad.

---

## What a Plugin is

A Plugin is a bundle of harness primitives — Skills, Commands, Hooks, Custom Agents, and MCP server references — packaged so a teammate can install it in one step. Before Plugins, sharing a useful setup meant "clone this folder, copy these files, edit this settings file." After Plugins, it's one install command and the recipient has your whole capability.

Two properties matter:

- **Unit of distribution.** A Plugin is how you ship harness work to the rest of the team (or the rest of the company, or the open-source community).
- **Coherent bundle.** A Plugin groups primitives that belong together — one workflow's worth of tools, not a random collection.

The mental model: a Plugin is to Skills/Commands/Hooks/Agents what an npm package is to files. The primitives still exist individually; the Plugin is just the shipping container.

---

## When to package as a Plugin

Use a Plugin when *both* of these are true:

- You have two or more primitives that are used together. A single Skill doesn't need a Plugin — just commit it to `.claude/skills/`.
- The bundle is valuable to someone other than you. Personal-only bundles don't need the packaging overhead.

Typical Plugin shapes:

- **Team workflow bundle** — "our PR workflow" = a Skill for spec check + a Command for PR open + a Hook for pre-commit + a review Agent.
- **Language/framework bundle** — ".NET + EF Core toolkit" = migration Skill + test-writer Agent + doc-writer Agent + conventions in `AGENT.md` snippets.
- **Domain bundle** — "DevLog toolkit" = new-entry Command + tag-inference Skill + entry-review Agent.

Don't package for its own sake. A Plugin with one primitive is just overhead.

---

## Packaging format

A Plugin is a folder with a manifest plus the primitives themselves. The canonical shape in Claude Code is roughly:

```
devlog-toolkit/
├── plugin.json              # manifest: name, version, description
├── README.md                # what the Plugin does, how to install, commands list
├── skills/
│   └── write-migration/SKILL.md
├── commands/
│   ├── new-entry.md
│   └── review-diff.md
├── agents/
│   ├── review.md
│   ├── test-writer.md
│   └── doc-writer.md
├── hooks/
│   └── block-secrets.sh
└── settings.json            # hooks registration, any other config
```

The manifest is the thing that makes it a Plugin rather than a loose folder. A minimal example:

```json
{
  "name": "devlog-toolkit",
  "version": "0.3.0",
  "description": "Skills, Commands, Agents, and Hooks for the DevLog app — PR workflow, migrations, review.",
  "author": "Platform Engineering",
  "commands": ["new-entry", "review-diff"],
  "agents": ["review", "test-writer", "doc-writer"],
  "skills": ["write-migration"],
  "hooks": ["block-secrets"]
}
```

The exact schema varies across tool versions. What stays stable: a name, a version, a description, and an enumeration of what's inside. Read your tool's docs for the current schema.

---

## What goes in a Plugin

A well-scoped Plugin answers one workflow, not "everything our team does." Good contents:

- Two to six Commands, each under ~100 lines.
- Two to four Custom Agents, each with tight tool scopes.
- One to three Skills, each with a precise `description`.
- Zero to two Hooks, in project scope and logging to a known file.
- A `README.md` that explains what the Plugin does, how to install, and what you get.

Bad contents:

- Half-finished Skills you intend to polish later.
- Hooks that only work on your laptop (absolute paths, personal env vars).
- Skills or Commands that secretly depend on `AGENT.md` fields that aren't in the Plugin's README.
- Sensitive data — credentials, internal URLs, client names.

Rule of thumb: the `README.md` is the acceptance test. If you can't describe what the Plugin does in one paragraph, it's not ready.

---

## Versioning and distribution

Version Plugins from day one. `0.1.0` is a fine starting point. Bump minor on additive changes (new Command, new Skill), bump patch on fixes, bump major when you break a contract a teammate relied on.

Distribution happens through whatever mechanism your tool supports:

- Repo-local — commit the Plugin to the repo alongside `.claude/` so the team gets it by cloning.
- Plugin registry / marketplace — if your tool has one (Claude Code has an emerging ecosystem; verify against current docs).
- Git URL — many tools can install Plugins directly from a Git repo URL.

Whatever the mechanism, the discipline is the same: tag releases, keep a changelog, and don't break existing consumers without a major bump.

---

## Plugins vs the other primitives

Three quick disambiguations:

- **Plugin vs Skill** — a Skill is one playbook; a Plugin is a collection of playbooks (plus Commands, Agents, Hooks).
- **Plugin vs `.claude/` folder** — your `.claude/` folder is a *private* collection for this repo. A Plugin is a *shippable* collection intended to be installed into other repos.
- **Plugin vs MCP server** — MCP gives the agent new tools (covered next session). A Plugin is a bundle of harness primitives. A Plugin can *reference* MCP servers it expects to be installed, but it isn't an MCP server itself.

---

## The discipline: ship like a product

The difference between "cool setup on my laptop" and "team-wide capability" is discipline. A shippable Plugin has:

- **A README that assumes nothing.** A teammate installs it cold — no Slack threads, no prior context.
- **Self-contained primitives.** If the Plugin's Skill references `AGENT.md`, the README says which fields it expects and shows a sample. No implicit dependencies.
- **Versioning.** Someone who installed 0.2.0 shouldn't be broken by 0.3.0 without a migration note.
- **Changelog.** One line per version. "Added doc-writer agent. Tightened review agent tool scope."

Half-finished Plugins are worse than no Plugin — teammates install, get burned, and stop trusting your work.

---

## Common mistakes

- **Packaging half-finished primitives.** "I'll fix the description field later" — you won't. Ship primitives that are good enough for a teammate's day-one use.
- **Overloading a single Plugin.** Twelve Skills, eight Commands, five Agents — the Plugin is now three Plugins pretending to be one. Split it.
- **Absolute paths or personal env vars.** The Plugin works on your laptop and nowhere else. Everything resolvable from the repo root.
- **No README.** Installing a Plugin with no README is a scavenger hunt. Write the README first.

---

## Key Takeaways

- A Plugin bundles Skills, Commands, Hooks, Custom Agents, and MCP references into one installable unit. It's the unit of distribution for harness work — the upgrade from "copy my folder" to "install this."
- Plugins package coherent workflows, not dumps. One workflow per Plugin is usually right; two to six Commands, two to four Agents, one to three Skills is a healthy shape.
- Ship like a product: manifest with a version, README that assumes nothing, changelog. Half-finished Plugins erode team trust — don't package primitives until they're good enough for a teammate's day-one use.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code plugins** — packaging format and manifest reference · https://docs.anthropic.com/en/docs/claude-code/plugins `[verify URL]`
- **Anthropic — Claude Code extensibility overview** — how Skills/Commands/Hooks/Agents compose into a Plugin · https://docs.anthropic.com/en/docs/claude-code/overview `[verify URL]`

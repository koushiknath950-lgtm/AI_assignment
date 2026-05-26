# `AGENT.md` / `CLAUDE.md` / `.cursorrules`: A Format Primer
<!-- session: 03-context-and-memory · estimated read: ~10 min -->

**What this covers:** The project-scoped context file — what it is, why every major AI coding tool supports some flavor of it, and the sections a well-formed one includes.

---

## One idea, four filenames

Every major AI coding tool ships the same feature under a different name:

- **Claude Code** reads `CLAUDE.md` from the repo root (and subfolders) automatically.
- **Cursor** reads `.cursorrules` (legacy) and `.cursor/rules/*.md` (newer format).
- **GitHub Copilot** reads `.github/copilot-instructions.md`.
- **Cross-tool convention** proposes `AGENT.md` at the repo root as the neutral filename.

The concept is identical in all four: a plain-text file, committed to the repo, that the agent reads *automatically* at session start. You don't paste it into chat. You don't re-explain it each morning. It's already in context the moment the tool opens the project.

This file is the single highest-leverage artifact in the course. Written once, paid back every session after.

---

## Why it pays off

Without a project context file, every developer on the team re-teaches the same conventions to the agent on day one, day two, day three. Every session starts with "we use .NET 8, not Framework" or "don't use xUnit, we're on NUnit" or "our logger is Serilog via `ILogger<T>`, not Console.WriteLine." That's waste — real tokens, real typing time, real inconsistency across teammates.

The project context file collapses that tax. Three first-order benefits:

1. **Convention consistency.** Every teammate's agent sees the same rules. Output style stops drifting person to person.
2. **Hallucination reduction.** "Use EF Core, not Dapper" written once prevents the model from inventing repository patterns you don't use.
3. **Onboarding.** A new teammate reads `AGENT.md` and learns the stack in two minutes. It's also a README upgrade.

The fourth benefit is subtler: writing `AGENT.md` forces the team to articulate conventions that were previously tribal knowledge. That exercise alone is worth the hour it takes.

---

## The sections of a well-formed project context file

The specific filename varies by tool, but the content shape is the same. A strong file covers six areas:

### 1. Project overview

One paragraph. What is this codebase? Who uses it? What's it for? Avoid marketing language — state what the service does.

### 2. Tech stack

Short, specific, version-pinned.

```
- Backend: .NET 8, ASP.NET Core, EF Core 8
- Frontend: Angular 17 with standalone components and signals
- Database: PostgreSQL 16
- Logging: Serilog (structured) → CloudWatch
- Tests: xUnit + FluentAssertions; Jest for frontend
```

Versions matter because idiomatic code differs across versions. "Use signals, not observables for local state" is an Angular 17+ answer; "Use EF Core `.Include()`, not `.ThenInclude()` for single-level joins" is a version-sensitive nudge.

### 3. Directory layout

A quick tree of top-level folders with one-line purposes. The agent uses this to decide where new files belong. Don't paste the full tree — three to six top-level folders is enough.

### 4. Conventions

The rules your team actually enforces. Examples:

- Naming: `PascalCase` for public members, `camelCase` for locals, `_camelCase` for private fields
- Null handling: prefer `Result<T>` over null returns in service layer
- DI: constructor injection, no service locators
- Logging: `ILogger<T>` with structured properties, no string interpolation in log calls
- Frontend state: signals for local; RxJS only at the API boundary

Keep it scannable. Bullets beat paragraphs.

### 5. Test and build commands

Exact commands, copy-pasteable. This is what the agent runs (or tells you to run) when you say "make sure tests pass."

```
- Build: dotnet build
- Test (backend): dotnet test --no-restore
- Test (frontend): pnpm test
- Run local: docker compose up -d && dotnet watch run
```

Include the non-obvious ones: linters, format checks, migration commands. "Run `dotnet ef database update` after pulling main" belongs here.

### 6. "Don't do" rules

The highest-ROI section. Every team has three to five rules that are counterintuitive — the ones you catch in code review every month. Write them down.

- Don't introduce new NuGet/npm packages without approval
- Don't use `DateTime.Now` — use `IClock.UtcNow` for testability
- Don't call `HttpClient` directly — use the typed clients in `Infrastructure.Http`
- Don't add migrations outside the `Database.Migrations` project
- Don't put business logic in controllers — delegate to services

Each one prevents a class of bad AI output.

### 7. Domain glossary

Project-specific nouns that don't show up on Wikipedia. "An *entry* is a DevLog post; a *tag* is an inferred label; a *summary* is a weekly rollup." Two lines each. The agent needs these to understand code that reads `entry.AddTag(...)`.

---

## What NOT to put in it

A stuffed `AGENT.md` is worse than a missing one — it burns tokens on every turn and buries the rules that matter. Exclude:

- **Secrets, credentials, connection strings.** `AGENT.md` is committed. Secrets go to your secret manager.
- **Transient TODOs.** "Finish the refactor by Friday" belongs in a task tracker, not a persistent context file.
- **Full API documentation.** If it's searchable in the codebase or OpenAPI spec, don't duplicate it here.
- **Onboarding docs better served by a wiki.** `AGENT.md` is for the agent. README is for humans. They overlap but aren't identical.

Rule of thumb: if the section is longer than a screen, it's probably too much. Aim for under 200 lines total.

---

## Tool-specific variations worth knowing

- **Claude Code** reads `CLAUDE.md` at the repo root *and* `CLAUDE.md` files in subdirectories (nested context). Subdirectory files layer onto the root file.
- **Cursor** reads `.cursorrules` (single file) or `.cursor/rules/*.md` (per-scope files). The newer format lets you scope rules to specific file globs.
- **GitHub Copilot** reads `.github/copilot-instructions.md`. One file, repo-wide.
- **Cross-tool `AGENT.md`** — the emerging convention. Many teams now keep `AGENT.md` as the source of truth and symlink or copy to tool-specific filenames.

If your team uses multiple tools, pick one canonical file and symlink the rest. Don't hand-maintain four copies.

---

## Keeping it fresh

A stale `AGENT.md` is worse than none — it teaches the wrong conventions confidently. Two practices keep it current:

- **Review on every convention change.** New test library? Update `AGENT.md` in the same PR. New "don't do" rule discovered in code review? Add it the same day.
- **Own it explicitly.** Pick one person per quarter to audit it end to end. An unowned file rots fast.

Treat `AGENT.md` as code. It belongs in PR review. It belongs in the changelog when rules change.

---

## Key Takeaways

- `AGENT.md` / `CLAUDE.md` / `.cursorrules` are the same idea under different filenames — a committed, project-scoped file the agent reads automatically every session.
- A well-formed file has seven sections: overview, tech stack, directory layout, conventions, test/build commands, "don't do" rules, and domain glossary. Keep it under ~200 lines.
- Secrets, transient TODOs, and duplicated API docs do not belong. Stuffing this file buries the rules that matter.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Claude Code memory (CLAUDE.md)** — official docs for the project memory file · https://docs.anthropic.com/en/docs/claude-code/memory
- **agent.md specification** — cross-tool convention for project-scoped agent instructions · https://agent.md `[verify URL]`
- **Cursor — Rules for AI** — `.cursorrules` and project rules authoring reference · https://docs.cursor.com/context/rules-for-ai `[verify URL]`
- **GitHub Copilot — Repository custom instructions** — `.github/copilot-instructions.md` format · https://docs.github.com/en/copilot/customizing-copilot/adding-repository-custom-instructions-for-github-copilot `[verify URL]`

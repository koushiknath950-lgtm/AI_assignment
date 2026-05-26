# DevLog — Agent instructions

## Overview

Session-based DevLog for AI-assisted development on a **.NET + Angular** product. Journal intent, tools, and outcomes in `docs/devlog/`. Tool routing: `docs/tool-model-routing.md`.

## Tech stack

| Layer | Technology |
|-------|------------|
| Backend | .NET 8, ASP.NET Core, EF Core, xUnit, FluentAssertions |
| Frontend | Angular 17+ (standalone, signals), TypeScript strict, TailwindCSS |
| Database | PostgreSQL (local: Docker Compose when introduced) |

## Directory layout (target)

```
src/Api              # Controllers, API DTOs
src/Application      # Use cases, interfaces
src/Domain           # Entities, domain rules
src/Infrastructure   # EF Core, external clients
src/Web              # Angular SPA
tests/Unit
tests/Integration
```

## Cursor rules

Project-specific AI rules live in `.cursor/rules/`:

| Rule | Applies |
|------|---------|
| `project-core.mdc` | Always — stack, layout, scope |
| `security.mdc` | Always — secrets, auth, client IP |
| `pr-git.mdc` | Always — branches, commits, PRs |
| `typescript-standards.mdc` | `**/*.ts` |
| `angular-patterns.mdc` | `src/Web/**/*.ts` |
| `angular-templates.mdc` | `src/Web/**/*.html` |
| `dotnet-api.mdc` | `src/**/*.cs` |
| `api-design.mdc` | `src/Api/**` |
| `ef-core.mdc` | `src/Infrastructure/**`, `src/Domain/**` |
| `error-handling.mdc` | `src/**/*.{cs,ts}` |
| `testing.mdc` | `tests/**`, `*.spec.ts`, `*Tests.cs` |
| `spec-workflow.mdc` | `specs/**`, `*.spec.md` |
| `devlog-docs.mdc` | `docs/**`, `team/**`, `*.md` |

## Plan mode

Use Plan mode before **API + Angular** work in the same change. Skip for docs-only or single-file fixes. See `team/README.md`.

## Don't do

- Add NuGet/npm packages without approval
- Put business logic in controllers or Angular components (use Application / services)
- Commit secrets, `.env`, or connection strings
- Hard-code model IDs or API keys

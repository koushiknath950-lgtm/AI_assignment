# AI_assignment

Session-based **DevLog** for AI-assisted development on a **.NET + Angular** product.

## DevLog pitch

We are building a **DevLog**: a lightweight journal of how we work with AI across each session—not only what merged, but *what we asked*, *which tools and models we used*, *what shipped*, and *what we would change next time*.

That gives teammates and our mentor (**Ananth**) a clear trail from intent → implementation → review. Entries live under [`docs/devlog/`](docs/devlog/); tool and model choices are governed by [`docs/tool-model-routing.md`](docs/tool-model-routing.md).

## Team

Team forming (3 members); mentor **Ananth**. Roster: **[team/README.md](team/README.md)**.

## Stack

- **Backend:** .NET (ASP.NET Core) — typed APIs, strong tooling, fits enterprise services and auth.
- **UI:** Angular (TypeScript) — structured SPA with clear conventions for a reviewable, component-based frontend.

## Documentation

- **Agent instructions** — [AGENTS.md](AGENTS.md) (stack, layout, Cursor rules index)
- **Tool & model routing** — [docs/tool-model-routing.md](docs/tool-model-routing.md) (Cursor, Claude, Copilot · Haiku, Sonnet, Opus)
- **DevLog** — [docs/devlog/](docs/devlog/) (one file per session)
- **Team & Plan mode** — [team/README.md](team/README.md)

## Repository layout

```
AI_assignment/
├── README.md                 # This file — pitch, stack, index
├── AGENTS.md                 # Agent instructions (stack, layout, don'ts)
├── LICENSE
├── .gitignore
├── .cursor/rules/            # Cursor rules (.NET, Angular, TypeScript)
├── docs/
│   ├── README.md
│   ├── tool-model-routing.md
│   └── devlog/               # One markdown file per session
└── team/
    └── README.md
```

## Getting started

```bash
git clone https://github.com/koushiknath950-lgtm/AI_assignment.git
cd AI_assignment
```

Application code (API + Angular app) lands in follow-up PRs after mentor review of Session 1 setup.

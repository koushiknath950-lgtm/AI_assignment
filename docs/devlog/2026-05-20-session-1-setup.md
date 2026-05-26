# Session 2026-05-20 — Session 1 repo setup

**Author:** Koushik Nath Bingi  
**Tools:** Cursor  
**Models:** Sonnet

## Goal

Complete Session 1 deliverables: team roster, stack choice (.NET + Angular), tool/model routing doc, DevLog structure, `.gitignore`, `LICENSE`, and a mentor-reviewable repo layout before application code.

## What we asked AI

- Set up team README (Koushik, mentor Ananth, TBD members) and document stack in root README.
- Switch stack from an earlier FastAPI/React draft to **.NET (ASP.NET Core)** and **Angular**.
- Improve README formatting (bullets instead of wide tables).
- Scaffold docs as a senior architect would: `docs/tool-model-routing.md`, `docs/devlog/`, Plan-mode rules in `team/README.md`, .NET/Angular `.gitignore`.

## What shipped

- [README.md](../../README.md) — DevLog pitch, stack, documentation index, repo layout.
- [team/README.md](../../team/README.md) — members, mentor Ananth, Plan-mode discipline.
- [docs/tool-model-routing.md](../tool-model-routing.md) — Cursor / Claude / Copilot and Haiku / Sonnet / Opus routing.
- [.gitignore](../../.gitignore), [LICENSE](../../LICENSE).
- This DevLog entry.

*PR:* open on branch `assignment1` when committed.

## Routing notes

- **Cursor Agent · Sonnet** for all Session 1 work (see **Session 1 — what we actually used** in [tool-model-routing.md](../tool-model-routing.md)).
- Plan mode skipped — docs only, no API + UI in one change.
- No Haiku, Opus, Claude, or Copilot this session; Session 2+ rows documented in the same file.

## Retrospective

**Worked:** Iterating README/team format with the mentor’s stack (.NET + Angular) kept docs readable. Separating `docs/` from future `src/` makes Session 1 review clean.

**Next time:** Add Members 2–3 when Ananth assigns; start Session 2 with Plan mode before first API + Angular feature; log each session as a new dated file in this folder.

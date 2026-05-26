# Tool & model routing

**Team:** Koushik Nath Bingi (Member 1) · Members 2–3 TBD · Mentor **Ananth**  
**Stack:** .NET (ASP.NET Core) + Angular (TypeScript)  
**Plan mode:** [team/README.md](../team/README.md)

How we route work across **Cursor**, **Claude**, and **Copilot**, and across **Haiku**, **Sonnet**, and **Opus**.

---

## Master routing matrix

| Work type | Primary tool | Model tier | Fallback | Session 1 actual? |
|-----------|--------------|------------|----------|-------------------|
| Repo/doc scaffold (README, team, docs, `.gitignore`) | Cursor Agent | Sonnet | Opus if stuck | **Yes** — 2026-05-20 |
| Exploratory search (`git status`, find files) | Cursor Agent | Haiku / fast | Sonnet | **Yes** — Sonnet used |
| Single-file markdown or config fix | Cursor Agent | Sonnet | Haiku | **Yes** — stack bullet edits |
| API + Angular feature (same PR) | Cursor Plan → Agent | Sonnet | Opus | No — Session 2 |
| Mentor PR summary for Ananth | Claude | Haiku | Sonnet | No — planned |
| DTO / test / template at cursor | Copilot | fast | Sonnet | No — planned |
| Security review (auth, secrets, PII) | Cursor Ask or Claude | Sonnet | Opus | No — planned |
| Stuck after 2 Sonnet retries | Cursor Agent | Opus | Sonnet to implement | No — not needed in S1 |

---

## Principles

1. **Cheapest tier that completes the task correctly** — escalate only when quality, security, or context size requires it.
2. **One primary tool per task** — avoid bouncing the same edit across three assistants.
3. **Plan before API + UI together** — new endpoint + Angular screen → Plan mode, then Agent · Sonnet.
4. **Log what we actually used** — [devlog/](devlog/) + changelog below.

---

## Session 1 — what we actually used (2026-05-20)

Explored and shipped repo setup on branch `assignment1` using **Cursor Agent only** (no Claude, Copilot, Haiku, or Opus this session).

| What we did | Tool | Model | Result |
|-------------|------|-------|--------|
| Check repo state (`git status`, initial commit vs local files) | Cursor Agent + terminal | Sonnet | Confirmed `main` had placeholder README; local docs were unstaged |
| Team README — Koushik, mentor Ananth, TBD members | Cursor Agent | Sonnet | [team/README.md](../team/README.md) |
| Stack in root README — switched FastAPI/React → **.NET + Angular** | Cursor Agent | Sonnet | [README.md](../README.md) bullets (no wide tables) |
| Full Session 1 scaffold — routing doc, devlog, `.gitignore`, LICENSE, Plan-mode rules | Cursor Agent | Sonnet | `docs/`, `.gitignore`, [LICENSE](../LICENSE) |
| DevLog with real session data (not empty template) | Cursor Agent | Sonnet | [devlog/2026-05-20-session-1-setup.md](devlog/2026-05-20-session-1-setup.md) |
| Revert mistaken full scaffold (earlier chat) then rebuild lean → full | Cursor Agent | Sonnet | Kept git history clean on `main` |

**Session 1 routing note:** Documentation-only, no `src/` yet — **Plan mode not required** per team rules. **Sonnet** was enough for multi-file markdown and .gitignore; no escalation.

---

## Quick decision (default for Session 2+)

```
Exploratory / "where is X in the solution?"  → Cursor Agent · Haiku (or fast)
Single .cs / .ts file / test / lint fix        → Cursor Agent · Sonnet
New API endpoint + Angular feature together  → Cursor Plan → Agent · Sonnet
Stuck after 2 Sonnet attempts on same task     → Cursor Agent · Opus → Sonnet to implement
DTO / component boilerplate at cursor          → Copilot · fast
PR description for Ananth / DevLog polish      → Claude · Haiku → Sonnet if long
JWT / auth / PII in diff review                → Cursor Ask · Sonnet → Opus if needed
```

---

## Routing by work type (.NET + Angular)

### Cursor (Agent / Plan / Ask)

- **Haiku / fast** — `grep`/`glob` for `*.cs` / `*.ts`, rename symbol, fix typo in `README`, read solution layout.
- **Sonnet** — `Program.cs`, controllers, services, Angular components, unit tests, EF migrations, multi-file doc updates (Session 1 pattern).
- **Plan → Sonnet** — *Next:* first login API + Angular sign-in page; shared DTOs; anything under future `src/Api` and `src/Web` in one PR.
- **Opus** — *Not used yet.* Reserve for auth design, DI/lifetime bugs, or Sonnet failing twice on the same feature.

### Claude (chat / projects)

- **Haiku** — *Planned:* PR title/body for mentor review, short answers to Ananth’s questions.
- **Sonnet** — *Planned:* compare Angular state management options before we lock one in Plan mode.
- **Opus** — security review before production config (secrets, CORS, auth).

### Copilot (inline in Visual Studio / VS Code)

- **Use for** — `record` DTOs, Angular `FormGroup` boilerplate, xUnit test method stubs, `.csproj` package references.
- **Avoid for** — generating entire features; replacing Cursor Plan for API + UI design.

---

## Examples mapped to our repo (upcoming)

| Work | Tool | Tier | When |
|------|------|------|------|
| Add `dotnet new webapi` + `ng new` scaffold | Cursor Plan → Agent | Sonnet | Session 2 — first code PR |
| Implement `GET /api/health` only | Cursor Agent | Sonnet | No Plan mode (single surface) |
| Login API + Angular login component | Cursor Plan → Agent | Sonnet | Plan mode required |
| Mentor PR comment: “explain auth choice” | Claude | Haiku | Outside IDE |
| Write `[Authorize]` policy tests | Copilot inline + Cursor Agent | fast + Sonnet | Copilot skeleton, Sonnet fixes assertions |

---

## Model tier guide

- **Haiku** — search repo, one-line doc fix, “what does this file do?” *Escalate* if wrong file or API twice.
- **Sonnet** — **default** (all Session 1 work). Controllers, Angular services, refactors, executing an approved plan.
- **Opus** — only when Sonnet fails twice on the same task or Ananth flags security on auth/data.

---

## Tool roles (this team)

- **Cursor** — owner for repo, terminal, git, markdown docs, and all .NET/Angular implementation (Session 1 proved multi-file docs at Sonnet).
- **Claude** — mentor-facing prose and design comparisons when not in the IDE.
- **Copilot** — speed layer inside the editor; not used in Session 1.

---

## Session workflow

1. Classify task (explore / fix / feature / review / stuck).
2. Pick row from **Quick decision** or **Examples mapped to our repo**.
3. Plan mode if API + UI or unclear design — record plan in PR for **Ananth**.
4. Implement in Cursor Agent; log in [devlog/](devlog/).
5. Reviewer: Haiku/Sonnet on PR; Opus only for auth/secrets/PII.

---

## Changelog

- **2026-05-20** — Initial table; Session 1 filled with observed Cursor · Sonnet usage (docs scaffold, .NET/Angular stack) — Koushik Nath Bingi

# Implementation Plan: AI-Powered Database Query Assistant

**Branch**: `003-database-query-assistant` | **Date**: 2026-06-12 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/003-database-query-assistant/spec.md`

---

## Summary

Build an AI-powered database assistant that lets users query enterprise SQL Server data using natural language. Claude (via Anthropic .NET SDK) orchestrates tool calls against a .NET 9 Clean Architecture backend; EF Core repositories execute read-only queries; conversation context is persisted in SQL Server; optional RAG over Qdrant injects business knowledge into Claude's context. An Angular frontend provides the chat UI.

---

## Technical Context

**Language/Version**: C# 13 / .NET 9 (backend); TypeScript / Angular 17+ (frontend)

**Primary Dependencies**:
- `Anthropic.SDK` — Claude API client for .NET
- `Microsoft.EntityFrameworkCore.SqlServer` (9.x) — ORM for SQL Server
- `Qdrant.Client` — Vector store for RAG knowledge retrieval
- `Serilog.AspNetCore` — Structured logging
- `FluentValidation.AspNetCore` — Input validation

**Storage**: SQL Server 2022 — database `EnterpriseAssistant`, two connection strings (read-only for enterprise data, read-write for conversation memory)

**Connection Strings**:

```json
"ConnectionStrings": {
  "ReadOnlyConnection": "Server=localhost;Database=EnterpriseAssistant;User Id=db_assistant_reader;Password=R3ad0nly!Asst#2026;TrustServerCertificate=True;MultipleActiveResultSets=True;CommandTimeout=30",
  "AppConnection":      "Server=localhost;Database=EnterpriseAssistant;User Id=db_assistant_app;Password=App!Asst#2026Rw;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```

> **Development / local override** — use `sa` while bootstrapping before dedicated logins are created:
> ```
> Server=localhost;Database=EnterpriseAssistant;User Id=sa;Password=Welcome@123;TrustServerCertificate=True;MultipleActiveResultSets=True
> ```

**Testing**: xUnit 2.x + Testcontainers (SQL Server containers for integration tests) + Moq (unit test mocks)

**Target Platform**: Linux/Windows server; Angular SPA served separately or from API static files

**Project Type**: Web application (REST API + SPA frontend)

**Performance Goals**: <2s p95 response for typical queries; <5s for RAG-augmented queries; supports 50 concurrent users

**Constraints**: Read-only DB access enforced at connection level; no raw SQL from user input; page size ≤500 records; 30s query timeout

**Scale/Scope**: Enterprise single-tenant deployment, ~10M records per table, ~50 concurrent users

---

## Constitution Check

*The project constitution is a default template (no project-specific constraints ratified).*

No gates violated. Proceeding.

---

## Project Structure

### Documentation (this feature)

```text
specs/003-database-query-assistant/
├── plan.md              ✅ This file
├── research.md          ✅ Phase 0 output
├── data-model.md        ✅ Phase 1 output
├── quickstart.md        ✅ Phase 1 output
├── contracts/
│   └── api.md           ✅ Phase 1 output
└── tasks.md             ← Phase 2 output (/speckit-tasks — not yet created)
```

### Database Scripts

```text
database/
├── 01-create-database.sql   # Creates EnterpriseAssistant database
├── 02-create-schemas.sql    # Creates dbo (business) and chat (memory) schemas
├── 03-create-tables.sql     # All four tables + indexes
├── 04-create-logins.sql     # db_assistant_reader + db_assistant_app logins/permissions
├── 05-seed-data.sql         # 20 customers + 40 orders (dev/test data)
└── 06-verify.sql            # Smoke-test queries to confirm setup
```

### Source Code (repository root)

```text
src/
├── DatabaseAssistant.Api/
│   ├── Controllers/
│   │   └── ChatController.cs
│   ├── Middleware/
│   │   └── RequestLoggingMiddleware.cs
│   └── Program.cs
│
├── DatabaseAssistant.Application/
│   ├── Agents/
│   │   └── AgentService.cs          # Claude agentic loop
│   ├── Tools/
│   │   ├── IAiTool.cs               # Tool interface
│   │   ├── ToolRegistry.cs          # DI-based tool discovery
│   │   ├── CustomerSearchTool.cs
│   │   ├── CustomerCountTool.cs
│   │   ├── OrderSearchTool.cs
│   │   └── OrderCountTool.cs
│   └── Services/
│       ├── ConversationService.cs
│       ├── CustomerService.cs
│       ├── OrderService.cs
│       └── PermissionService.cs
│
├── DatabaseAssistant.Domain/
│   ├── Entities/
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   ├── Conversation.cs
│   │   └── ConversationMessage.cs
│   └── Interfaces/
│       ├── ICustomerRepository.cs
│       ├── IOrderRepository.cs
│       └── IConversationRepository.cs
│
└── DatabaseAssistant.Infrastructure/
    ├── Database/
    │   ├── EnterpriseReadDbContext.cs
    │   ├── ConversationDbContext.cs
    │   └── Migrations/
    ├── Repositories/
    │   ├── CustomerRepository.cs
    │   ├── OrderRepository.cs
    │   └── ConversationRepository.cs
    ├── Claude/
    │   └── AnthropicClientFactory.cs
    └── VectorStore/
        ├── QdrantKnowledgeStore.cs
        └── KnowledgeIndexer.cs

frontend/
└── src/
    └── app/
        ├── chat/
        │   ├── chat.component.ts
        │   ├── chat.component.html
        │   └── chat.service.ts
        └── shared/
            ├── models/
            │   └── chat.models.ts
            └── auth/
                └── auth.interceptor.ts

knowledge/
├── customers.md
├── orders.md
└── business-rules.md

tests/
├── DatabaseAssistant.UnitTests/
│   ├── Tools/
│   ├── Agents/
│   └── Services/
└── DatabaseAssistant.IntegrationTests/
    ├── Api/
    ├── Repositories/
    └── Fixtures/
```

**Structure Decision**: Clean Architecture (.NET multi-project solution). Enforces the core security constraint — Domain layer has zero infrastructure dependencies; Application layer depends only on Domain interfaces; Infrastructure implements those interfaces. The AI agent in Application cannot reach the database directly, only through injected `ICustomerRepository` / `IOrderRepository`.

---

## Implementation Phases

### Phase 0: Database Setup

**Goal**: Provision the `EnterpriseAssistant` SQL Server database with all tables, logins, and seed data so every subsequent phase has a real database to work against.

**Scripts** (run in order against `Server=localhost;User Id=sa;Password=Welcome@123;TrustServerCertificate=True`):

| Script | What it does |
|--------|-------------|
| [01-create-database.sql](../../database/01-create-database.sql) | Creates `EnterpriseAssistant` database |
| [02-create-schemas.sql](../../database/02-create-schemas.sql) | Creates `dbo` (business) and `chat` (conversation memory) schemas |
| [03-create-tables.sql](../../database/03-create-tables.sql) | `dbo.Customers`, `dbo.Orders`, `chat.Conversations`, `chat.ConversationMessages` with all indexes |
| [04-create-logins.sql](../../database/04-create-logins.sql) | `db_assistant_reader` (SELECT on `dbo` only) + `db_assistant_app` (DML on `chat`, SELECT on `dbo`) |
| [05-seed-data.sql](../../database/05-seed-data.sql) | 20 customers (India, USA, UK, Germany, Australia, Japan, Brazil) + 40 orders with varied statuses |
| [06-verify.sql](../../database/06-verify.sql) | Row counts, customers by country, premium customers, date-filter smoke test |

**Run all scripts at once (PowerShell)**:

```powershell
$conn = "Server=localhost;User Id=sa;Password=Welcome@123;TrustServerCertificate=True"
1..6 | ForEach-Object {
    $file = "database/0$_-*.sql" | Resolve-Path
    sqlcmd -S localhost -U sa -P "Welcome@123" -i $file -b
}
```

**Run all scripts at once (bash / sqlcmd)**:

```bash
for f in database/0{1..6}-*.sql; do
  sqlcmd -S localhost -U sa -P "Welcome@123" -C -i "$f" -b
done
```

**Tables created**:

```
EnterpriseAssistant
├── dbo
│   ├── Customers   (Id, Name, Country, Status, Email, TotalPurchaseAmount, CreatedAt, UpdatedAt)
│   └── Orders      (Id, CustomerId→Customers, Status, TotalAmount, OrderDate, DeliveryDate, CreatedAt)
└── chat
    ├── Conversations        (Id, UserId, CreatedAt, LastActiveAt, IsExpired)
    └── ConversationMessages (Id, ConversationId→Conversations, Role, Content, SequenceNumber, CreatedAt)
```

**Business rules encoded in seed data**:
- **Premium customers** (TotalPurchaseAmount > 100,000): TCS, Infosys, Reliance Retail, Acme, Umbrella Corp, Pied Piper, Hooli, Bluestone, Kaisen, Quantum Soft India
- **Customers from India created this year (2026)**: Neon Technologies, Quantum Soft India — tests the two-step follow-up scenario
- **Inactive / Suspended customers**: HCL Technologies (Inactive), Initech (Suspended), Soylent Corp (Inactive)

**Definition of done**: `06-verify.sql` shows 20 Customers, 40 Orders, correct country groups, and correct premium customer list.

---

### Phase 1: Basic Agent Flow (Foundation)

**Goal**: Working `POST /api/chat` endpoint — Claude receives messages, selects tools, and tools execute (with stub data).

**Deliverables**:
1. .NET solution with all four project scaffolding (`Api`, `Application`, `Domain`, `Infrastructure`)
2. `IAiTool` interface and `ToolRegistry`
3. `AgentService` with Claude agentic loop (tool-use → execute → return result → continue)
4. `ChatController` with request/response models
5. Stub `CustomerSearchTool` (returns hardcoded data — no DB yet)
6. JWT middleware wired (accept dev token; no full auth server)
7. Serilog structured logging with `RequestId` + `ConversationId` enrichers
8. Swagger/OpenAPI documentation

**Definition of done**: Sending "Show customers from India" to `POST /api/chat` returns an answer from Claude using stub customer data, visible in logs with tool call recorded.

---

### Phase 2: Database Tools (EF Core + Repositories)

**Goal**: Replace stub data with real SQL Server queries through the repository pattern.

**Deliverables**:
1. `EnterpriseReadDbContext` with `Customer` and `Order` entity configs (no migrations — read-only)
2. `ICustomerRepository` + `CustomerRepository` — `SearchAsync`, `CountAsync` with `IQueryable` filter composition
3. `IOrderRepository` + `OrderRepository` — same pattern
4. `CustomerSearchTool`, `CustomerCountTool`, `OrderSearchTool`, `OrderCountTool` fully wired to repositories
5. Pagination enforcement (max 500, default 100) in all tools
6. Count-before-fetch safety check (return warning if `estimatedCount > 10,000`)
7. Query timeout (30s) set on `ReadOnlyConnection`
8. `ReadOnlyConnection` wired to `db_assistant_reader` login (created in Phase 0 / `04-create-logins.sql`)

**Definition of done**: "Show customers from India" queries real SQL Server and returns actual data. Filter combinations work. Page 2 returns next 100 records.

---

### Phase 3: Conversation Memory

**Goal**: Multi-turn conversations work — follow-up questions use prior context.

**Deliverables**:
1. `ConversationDbContext` with `Conversation` + `ConversationMessage` tables
2. EF Core migration applied at startup
3. `IConversationRepository` + `ConversationRepository` — load/save messages
4. `ConversationService` — create conversation, append messages (user + assistant turns)
5. `AgentService` updated to load conversation history and pass to Claude as `messages[]`
6. TTL background service — expire conversations inactive for 24h
7. `GET /api/chat/{conversationId}/history` endpoint
8. `DELETE /api/chat/{conversationId}` endpoint

**Definition of done**: Two-step scenario works end-to-end: (1) "Show customers from India" returns results; (2) "Only active ones" adds status=Active filter using context from turn 1.

---

### Phase 4: RAG Knowledge Retrieval

**Goal**: Claude understands business terminology (e.g., "premium customer") by retrieving relevant knowledge documents.

**Deliverables**:
1. `QdrantKnowledgeStore` — embed and store document chunks; query top-K by cosine similarity
2. `KnowledgeIndexer` — `dotnet run --seed-knowledge` command to index `/knowledge/*.md`
3. Knowledge documents: `customers.md`, `orders.md`, `business-rules.md`
4. `AgentService` updated to query Qdrant before each Claude call; inject retrieved context into system prompt
5. RAG results included in `ChatResponse.sources`
6. Embedding model configured (Voyage or Azure OpenAI)

**Definition of done**: "Show premium customers" returns customers with `TotalPurchaseAmount > 100,000` (business rule resolved from RAG context, not hardcoded).

---

### Phase 5: Security Hardening

**Goal**: Production-ready security — permission enforcement, field access control, and penetration-resistant design.

**Deliverables**:
1. `IPermissionService` + `PermissionService` — validates user claims against `FieldAccessPolicies` config
2. All tools call `PermissionService.EnsureAccess()` before executing; return `ACCESS_DENIED` error block on failure
3. Field-level projection — restricted fields excluded from query results for unauthorized users
4. `FieldAccessPolicies` loaded from `appsettings.json` (Customer/Order role-to-field mapping)
5. Security tests: unauthorized user gets denied, restricted fields are hidden, no SQL in tool responses
6. Rate limiting (`Microsoft.AspNetCore.RateLimiting`) — 10 req/min per user
7. Response validation — `AgentService` verifies Claude's final answer contains no raw DB identifiers or schema names

**Definition of done**: A user with `BasicUser` role cannot see `TotalPurchaseAmount`. A user with `SalesManager` role can. All security tests pass.

---

### Phase 6: Angular Frontend

**Goal**: Working chat UI connected to the API.

**Deliverables**:
1. Angular project scaffolding (standalone components, `HttpClient`)
2. `ChatService` — `POST /api/chat`, `GET /api/chat/{id}/history`
3. `ChatComponent` — message list, input box, send button, loading state
4. JWT `AuthInterceptor` — attaches Bearer token to all API requests
5. Conversation ID persisted in `sessionStorage` (survives page reload within session)
6. Tool call summaries displayed below assistant response (optional expandable)
7. Error states displayed (access denied, no results, timeout)

**Definition of done**: Full two-turn conversation works in the browser — search, see results, follow-up filter applied correctly.

---

## Cross-Cutting Concerns

### Logging (all phases)

- Serilog with structured logging enabled from Phase 1
- Fields logged per request: `RequestId`, `ConversationId`, `ToolName`, `ExecutionTimeMs`
- Sensitive fields excluded from logs: connection strings, API keys, `TotalPurchaseAmount`, customer email

### Error Handling (all phases)

| Scenario | Tool Response | User-Facing Answer |
|----------|-------------|-------------------|
| No records | `{ count: 0, results: [] }` | "No matching records found." |
| Permission denied | `{ error: "ACCESS_DENIED" }` | "You don't have access to this data." |
| Query timeout | `{ error: "TIMEOUT" }` | "Query timed out — try narrowing your filters." |
| Ambiguous request | No tool call | Claude asks clarifying question |
| Tool validation fail | `{ error: "INVALID_PARAMS", validation: [...] }` | Claude asks clarifying question |
| Oversized result | `{ warning: "...", estimated_count: N }` | Claude explains and suggests filters |

### Testing Strategy

| Test Type | Scope | Framework |
|-----------|-------|-----------|
| Unit | `IAiTool` input validation, `PermissionService` logic, filter building | xUnit + Moq |
| Integration | Full API request → Claude → tool → DB → response | xUnit + Testcontainers |
| Security | Permission denial, field hiding, no raw SQL in response | xUnit |

---

## Complexity Tracking

No constitution violations. All architectural choices (Clean Architecture, Repository pattern, Tool Registry) are required by the spec's security and controlled-access constraints.

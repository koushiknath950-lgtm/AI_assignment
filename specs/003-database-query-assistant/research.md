# Research: AI-Powered Database Query Assistant

**Phase 0 Output** | **Branch**: `003-database-query-assistant` | **Date**: 2026-06-12

## Claude Agent SDK Integration

**Decision**: Use the Anthropic .NET SDK (`Anthropic.SDK`) with manual tool-loop orchestration in a dedicated `AgentService`.

**Rationale**: The Anthropic .NET SDK provides full access to the Messages API including tool use (function calling). Claude's tool-use response flow (content blocks with `tool_use` type) supports multi-turn agentic loops where the assistant requests tool execution, the .NET service runs the tool, and sends results back as `tool_result` blocks. This is the correct pattern for deterministic, safe database access where the app — not Claude — controls what gets executed.

**Pattern**: Agentic loop runs in a `while(true)` inside `AgentService.ProcessAsync` until `stop_reason == "end_turn"`. Each `tool_use` block triggers the Tool Registry to dispatch the correct `IAiTool` implementation.

**Alternatives considered**:
- Semantic Kernel function-calling: More abstraction overhead; adds unnecessary complexity for a focused use case
- LangChain-style chain: No mature .NET equivalent; unnecessary for this architecture

---

## Tool-Use Architecture

**Decision**: Define tools as C# classes implementing `IAiTool`, registered in a `ToolRegistry` via DI. Tools serialize their JSON Schema input contract and Claude receives it in the system/tools array.

**Schema generation**: Use `System.Text.Json` with `JsonSchemaExporter` (available in .NET 9) or a lightweight custom attribute-based schema builder. Avoids pulling in third-party schema libs.

**Tool discovery**: All `IAiTool` implementations registered as `IEnumerable<IAiTool>` in DI; `ToolRegistry` builds the Claude `tools` array on startup.

**Alternatives considered**:
- Hard-coded tool array: Not extensible; rejected for maintainability
- Reflection-based auto-discovery: Fragile; explicit DI registration preferred

---

## RAG Pipeline

**Decision**: Use Qdrant as the vector database (self-hosted or cloud) with `Microsoft.SemanticKernel.Connectors.Qdrant` or the official `Qdrant.Client` NuGet package. Embeddings generated via Anthropic Voyage API (`voyage-3-large`) or fallback to `text-embedding-ada-002` via Azure OpenAI.

**Document structure**: Markdown files under `/knowledge` directory, each covering one entity or business rule domain. Documents are chunked at paragraph level (300-500 tokens), embedded, and stored in Qdrant collection `db_knowledge`.

**RAG trigger**: On every `AgentService.ProcessAsync` call, retrieve top-3 relevant chunks using cosine similarity against the user query. Inject retrieved context into the Claude system prompt as `## Business Context` section.

**Rationale**: RAG allows business rules and schema documentation to evolve independently of code. Updates to `customers.md` redeploy without code changes.

**Alternatives considered**:
- In-memory vector store (Semantic Kernel): Acceptable for small docs (<100 chunks) but not production-ready; Qdrant selected for durability
- Hard-coded system prompt: Not maintainable at scale; no dynamic retrieval

---

## Conversation Memory

**Decision**: Persist conversation history to SQL Server using EF Core in a `Conversations` table. In-request: load full `ConversationMessages` list, pass to Claude as `messages[]` array in chronological order.

**Session handling**: `ConversationId` (GUID) is client-managed. API accepts `conversationId` per request. New conversation auto-created on first message if ID not found.

**Message storage**: Store both `user` and `assistant` turns including `tool_use` and `tool_result` blocks as JSON in a `Content` (nvarchar(max)) column.

**Retention**: Conversations expire after 24 hours of inactivity (configurable). A background service (hosted service) purges old conversations.

**Alternatives considered**:
- Redis cache: Lacks durability; session loss on restart; rejected
- In-memory (scoped DI): Does not survive request boundaries for multi-turn; rejected

---

## Repository Pattern & EF Core Read-Only Access

**Decision**: Use separate read-only `DbContext` bound to a SQL Server login with `db_datareader` role only. No tracked entities; all queries use `.AsNoTracking()` by default.

**IQueryable approach**: Repositories expose `IQueryable<T>` internally for filter composition. Service layer calls `.ToListAsync()` after filter application to materialize. Pagination applied at service layer via `.Skip().Take()`.

**Alternatives considered**:
- Dapper: Better performance for read-heavy workloads but loses EF Core's model/migration benefits; consider for Phase 2 optimization

---

## Authorization Model

**Decision**: Claims-based authorization. Each API request carries a JWT with `userId`, `role`, and `allowedEntities[]` claims. A `PermissionService` checks claims before tool execution. Field-level restrictions defined in a `FieldAccessPolicy` static config (JSON file or DB table).

**Per-tool check**: Every `IAiTool.Execute` calls `IPermissionService.EnsureAccess(userId, entityName, requestedFields)`. Returns `403 Forbidden` response block to Claude if denied.

**Alternatives considered**:
- RBAC table in DB: More flexible but adds query overhead per tool call; static config chosen for v1 simplicity

---

## Pagination & Safety Limits

**Decision**:
- Default page size: 100 records
- Maximum page size: 500 records (configurable)
- Query timeout: 30 seconds (EF Core `CommandTimeout`)
- Hard cap: If estimated result count > 10,000, return warning to Claude (tool returns `{"warning": "Result set too large. Please add more filters.", "estimatedCount": N}`)

**Count optimization**: Use `.CountAsync()` before `.ToListAsync()` to detect oversized results without materializing them.

---

## Angular Frontend Integration

**Decision**: Angular 17+ with standalone components, `HttpClient` for API calls. No WebSocket for v1; polling-based or single request-response. Chat UI component displays message history, loading states, and tool call summaries.

**API communication**: Single `POST /api/chat` endpoint. Client sends `{ conversationId, message }`, receives `{ answer, toolCalls, sources }`. Angular chat service manages `conversationId` in `sessionStorage`.

**Alternatives considered**:
- SignalR for streaming: Better UX for long responses but added complexity; deferred to v2
- GraphQL subscriptions: Overkill for this pattern; rejected

---

## Project Structure Decision

**Selected**: Clean Architecture layered solution — separate .NET class library projects per layer.

```
src/
  DatabaseAssistant.Api/           (.NET 9 Web API, entry point)
  DatabaseAssistant.Application/   (Agent, Tools, Services — business logic)
  DatabaseAssistant.Domain/        (Entities, Interfaces — no framework deps)
  DatabaseAssistant.Infrastructure/ (EF Core, Repositories, Claude client, Qdrant)

frontend/
  src/app/
    chat/                          (Chat feature module)
    shared/                        (Shared components/services)

tests/
  DatabaseAssistant.UnitTests/
  DatabaseAssistant.IntegrationTests/
```

**Rationale**: Clean Architecture enforces the "AI must not access DB directly" constraint structurally — Domain has no infrastructure knowledge; Infrastructure depends on Domain interfaces only. Tool registry lives in Application layer, keeping AI orchestration decoupled from DB implementation.

---

## Technology Versions

| Technology | Version | Notes |
|------------|---------|-------|
| .NET | 9.0 | LTS-equivalent; `JsonSchemaExporter` available |
| EF Core | 9.0 | Aligns with .NET 9 |
| SQL Server | 2022 or Azure SQL | Read-only connection string in config |
| Anthropic .NET SDK | latest (Anthropic.SDK) | NuGet: `Anthropic.SDK` |
| Qdrant Client | latest | NuGet: `Qdrant.Client` |
| Angular | 17+ | Standalone component model |
| xUnit | 2.x | Unit + integration tests |
| Testcontainers | 3.x | SQL Server container for integration tests |

---

## Security Hardening Decisions

1. **No raw SQL exposure**: EF Core parameterized queries only; no `FromSqlRaw` with user input
2. **No Claude output to DB**: Claude responses are never used as DB query parameters
3. **Tool output only**: Agent system prompt instructs Claude to answer ONLY based on tool results, never from training knowledge
4. **Secrets management**: Connection strings and API keys in `appsettings.json` / environment variables / Azure Key Vault (not in code)
5. **Request logging**: Use structured logging (Serilog) with `RequestId` and `ConversationId` as enrichers; PII fields excluded from logs

---

## Error Handling Strategy

| Error | Tool Response | Claude Instruction |
|-------|-------------|-------------------|
| No records found | `{ "count": 0, "customers": [] }` | Claude reports "no matching records" |
| Permission denied | `{ "error": "ACCESS_DENIED", "message": "..." }` | Claude explains access restriction |
| Tool timeout | `{ "error": "TIMEOUT", "message": "Query timed out. Try narrowing filters." }` | Claude asks user to add more filters |
| Invalid parameters | `{ "error": "INVALID_PARAMS", "validation": [...] }` | Claude asks clarifying question |
| Ambiguous request | No tool call (Claude returns clarification request) | Handled in natural conversation |

---

## Knowledge Document Format

Each document in `/knowledge` follows this structure:

```markdown
# [Entity] Knowledge Document

## Entity Description
[What this entity represents in business terms]

## Fields
| Field | Business Meaning | Notes |
|-------|-----------------|-------|
| Name  | ...             | ...   |

## Business Rules
- [Rule name]: [Definition with measurable criteria]

## Relationships
- [Entity] has many [Other Entity] via [field]
```

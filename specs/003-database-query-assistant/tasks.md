# Tasks: AI-Powered Database Query Assistant

**Input**: Design documents from `/specs/003-database-query-assistant/`

**Prerequisites**: plan.md ✅ | spec.md ✅ | research.md ✅ | data-model.md ✅ | contracts/api.md ✅ | quickstart.md ✅

**Tests**: Integration + unit tests included in Polish phase per the spec's testing strategy.

**Organization**: Tasks grouped by user story to enable independent implementation and testing.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no shared dependencies)
- **[Story]**: Maps to user story from spec.md (US1–US6)
- Exact file paths included in every task description

## Path Conventions

```
src/DatabaseAssistant.Api/
src/DatabaseAssistant.Application/
src/DatabaseAssistant.Domain/
src/DatabaseAssistant.Infrastructure/
frontend/src/app/
knowledge/
database/          ← already created
tests/
```

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: .NET solution scaffolding, Angular init, and database bootstrap — must complete before any code is written.

- [X] T001 Create .NET solution file and four projects: `dotnet new sln -n DatabaseAssistant && dotnet new webapi -n DatabaseAssistant.Api && dotnet new classlib -n DatabaseAssistant.Application && dotnet new classlib -n DatabaseAssistant.Domain && dotnet new classlib -n DatabaseAssistant.Infrastructure` — add all to solution and set project references (Api→Application→Domain, Api→Infrastructure, Infrastructure→Domain)
- [X] T002 Add NuGet packages — `Anthropic.SDK`, `Microsoft.EntityFrameworkCore.SqlServer` (9.x), `Qdrant.Client`, `Serilog.AspNetCore`, `Serilog.Sinks.Console`, `FluentValidation.AspNetCore`, `Microsoft.AspNetCore.Authentication.JwtBearer` to the correct projects per the dependency graph in plan.md
- [ ] T003 [P] Scaffold Angular 17+ project: `ng new database-assistant-frontend --standalone --routing=false --style=css` in `frontend/`; confirm `HttpClientModule` imported in `app.config.ts`
- [ ] T004 [P] Run database bootstrap scripts in order against `Server=localhost;User Id=sa;Password=Welcome@123;TrustServerCertificate=True`: `database/01-create-database.sql` → `02-create-schemas.sql` → `03-create-tables.sql` → `04-create-logins.sql` → `05-seed-data.sql` → `06-verify.sql`; confirm 20 Customers and 40 Orders
- [X] T005 Create `src/DatabaseAssistant.Api/appsettings.json` with connection strings (`ReadOnlyConnection` using `db_assistant_reader`, `AppConnection` using `db_assistant_app`), `Anthropic` section (`ApiKey`, `Model`), `Qdrant` section, `Agent` limits, and `FieldAccessPolicies` block as specified in plan.md Technical Context
- [X] T006 [P] Create `src/DatabaseAssistant.Api/appsettings.Development.json` overriding connection strings to use `sa / Welcome@123` for local bootstrapping before dedicated logins are verified

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core abstractions and infrastructure that MUST be complete before any user story can be implemented.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [X] T00X Create `Customer.cs` and `Order.cs` domain entities in `src/DatabaseAssistant.Domain/Entities/` with all fields from data-model.md; include `CustomerStatus` and `OrderStatus` enums; no framework dependencies
- [X] T00X [P] Create `Conversation.cs` and `ConversationMessage.cs` domain entities in `src/DatabaseAssistant.Domain/Entities/` with all fields from data-model.md; include `MessageRole` enum
- [X] T00X [P] Create `ICustomerRepository.cs`, `IOrderRepository.cs`, and `IConversationRepository.cs` interfaces in `src/DatabaseAssistant.Domain/Interfaces/` — `ICustomerRepository` exposes `SearchAsync(CustomerSearchFilter)` and `CountAsync(CustomerSearchFilter)`; `IOrderRepository` exposes `SearchAsync(OrderSearchFilter)` and `CountAsync(OrderSearchFilter)`; `IConversationRepository` exposes `GetByIdAsync`, `CreateAsync`, `AppendMessageAsync`, `GetMessagesAsync`, `MarkExpiredAsync`
- [X] T01X Create `IAiTool.cs` interface in `src/DatabaseAssistant.Application/Tools/` with properties `Name`, `Description`, `InputSchema` (JsonElement) and method `ExecuteAsync(JsonElement parameters, string userId, IEnumerable<string> userRoles)`; create `ToolRegistry.cs` in same folder that accepts `IEnumerable<IAiTool>` via DI and builds the Claude `tools[]` array
- [X] T01X [P] Create application-layer model records in `src/DatabaseAssistant.Application/Models/`: `ChatRequest`, `ChatResponse`, `ToolCallSummary`, `KnowledgeSource`, `CustomerSearchFilter`, `CustomerSearchResult`, `CustomerSummary`, `OrderSearchFilter`, `OrderSearchResult`, `OrderSummary`, `AggregationResult` — use C# records, match shapes from data-model.md and contracts/api.md exactly
- [X] T01X Create `EnterpriseReadDbContext.cs` in `src/DatabaseAssistant.Infrastructure/Database/` targeting `ReadOnlyConnection`; configure `Customer` and `Order` with `.ToTable("Customers", "dbo")` / `.ToTable("Orders", "dbo")`; set `UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)` on the context; no migrations
- [X] T01X [P] Create `ConversationDbContext.cs` in `src/DatabaseAssistant.Infrastructure/Database/` targeting `AppConnection`; configure `Conversation` and `ConversationMessage` with `chat` schema; add initial EF Core migration (`dotnet ef migrations add InitialConversation --context ConversationDbContext --output-dir Database/Migrations`); apply on startup via `dbContext.Database.MigrateAsync()`
- [X] T01X Create `AnthropicClientFactory.cs` in `src/DatabaseAssistant.Infrastructure/Claude/` — wraps `Anthropic.SDK` client construction from `IOptions<AnthropicSettings>`; registers as singleton in DI
- [X] T01X [P] Create `RequestLoggingMiddleware.cs` in `src/DatabaseAssistant.Api/Middleware/` — generates `RequestId` (GUID), extracts `ConversationId` from request body if present, pushes both into Serilog `LogContext`; logs request start and end with duration in ms
- [X] T01X [P] Create `GlobalExceptionMiddleware.cs` in `src/DatabaseAssistant.Api/Middleware/` — catches unhandled exceptions, returns standardised `{ "error": "INTERNAL_ERROR", "message": "..." }` JSON; never exposes stack traces or connection strings
- [X] T01X Configure `Program.cs` with full DI registrations: Serilog pipeline (Console + structured JSON), JWT Bearer authentication (dev: accept any valid-format token), Swagger/OpenAPI, CORS for `localhost:4200`, `FluentValidation`, `DbContext` registrations, `AnthropicClientFactory`, `ToolRegistry`, middleware pipeline order
- [X] T01X [P] Configure Serilog in `src/DatabaseAssistant.Api/Program.cs` with output template that includes `{RequestId}`, `{ConversationId}`, `{ToolName}`, `{ExecutionTimeMs}`; add destructuring policy to exclude `Password`, `ApiKey`, `TotalPurchaseAmount`, `Email` from structured log payloads

**Checkpoint**: Compile the solution (`dotnet build`). All projects build clean with zero errors before proceeding.

---

## Phase 3: User Story 1 — Simple Entity Search (Priority: P1) 🎯 MVP

**Goal**: Users can ask "Show customers from India" or "List active orders" and get real data back from SQL Server through the Claude tool-calling loop.

**Independent Test**: `POST /api/chat` with `{ "message": "Show customers from India" }` returns an `answer` citing Indian customers and `toolCalls[0].toolName == "customer_search"`. No SQL appears anywhere in the response.

### Implementation

- [X] T019 Implement `CustomerRepository.cs` in `src/DatabaseAssistant.Infrastructure/Repositories/` — `SearchAsync` builds `IQueryable<Customer>` with optional `.Where` clauses for `Name` (LIKE), `Country` (exact), `Status` (enum parse), `CreatedAfter`/`CreatedBefore`, `PremiumOnly` (`TotalPurchaseAmount > 100000`), then applies `.Skip().Take()` for pagination; `CountAsync` returns `.CountAsync()` without pagination
- [X] T020 [P] Implement `OrderRepository.cs` in `src/DatabaseAssistant.Infrastructure/Repositories/` — same filter-composition pattern for `CustomerId`, `CustomerName` (join to Customers), `Status`, `OrderDateFrom`/`OrderDateTo`, `MinAmount`; all queries use `.AsNoTracking()`
- [X] T021 Implement `CustomerService.cs` in `src/DatabaseAssistant.Application/Services/` — calls `ICustomerRepository.SearchAsync`, projects results to `CustomerSummary` records (excludes `TotalPurchaseAmount` unless role permits), returns `CustomerSearchResult`; calls `CountAsync` before fetch and returns `Warning` if `estimatedCount > 10000`
- [X] T022 [P] Implement `OrderService.cs` in `src/DatabaseAssistant.Application/Services/` — same pattern as CustomerService for orders
- [X] T023 [P] Implement `CustomerSearchTool.cs` in `src/DatabaseAssistant.Application/Tools/` — `Name = "customer_search"`, JSON input schema matching contracts/api.md Tool section; `ExecuteAsync` deserialises `JsonElement` to `CustomerSearchFilter`, calls `CustomerService.SearchAsync`, serialises result to `JsonElement`; returns `{ "error": "INVALID_PARAMS" }` on bad input
- [X] T024 [P] Implement `CustomerCountTool.cs` in `src/DatabaseAssistant.Application/Tools/` — `Name = "customer_count"`, same filter schema as customer_search (minus page/pageSize); returns `{ "count": N, "filters_applied": [...] }`
- [X] T025 [P] Implement `OrderSearchTool.cs` in `src/DatabaseAssistant.Application/Tools/` — mirrors CustomerSearchTool for orders per contracts/api.md
- [X] T026 [P] Implement `OrderCountTool.cs` in `src/DatabaseAssistant.Application/Tools/` — mirrors CustomerCountTool for orders
- [X] T027 Implement `AgentService.cs` in `src/DatabaseAssistant.Application/Agents/` — accepts `ChatRequest`, builds Claude `messages[]` from request (single user turn for now), sends to `Anthropic.SDK` Messages API with `tools[]` from `ToolRegistry`; on `stop_reason == "tool_use"` dispatches each `tool_use` block to matching `IAiTool.ExecuteAsync`, sends `tool_result` blocks back; loops until `stop_reason == "end_turn"`; extracts final text block as `ChatResponse.answer`
- [X] T028 Implement `ChatController.cs` in `src/DatabaseAssistant.Api/Controllers/` with `POST /api/chat` — validates `ChatRequest` via FluentValidation, calls `AgentService.ProcessAsync`, returns `ChatResponse`; extracts `userId` and `roles` from JWT claims for downstream permission checks
- [X] T029 Register `CustomerRepository`, `OrderRepository`, `CustomerService`, `OrderService`, `CustomerSearchTool`, `CustomerCountTool`, `OrderSearchTool`, `OrderCountTool` in `Program.cs` DI container; `ToolRegistry` auto-discovers all `IAiTool` scoped registrations

**Checkpoint**: Manually POST `{ "message": "Show customers from India" }` to Swagger. Verify: answer mentions Indian customers, `toolCalls[0].toolName = "customer_search"`, no SQL or schema names in response. POST `{ "message": "Count active customers" }` — verify answer uses `customer_count` tool.

---

## Phase 4: User Story 2 — Conversational Context Awareness (Priority: P1)

**Goal**: Follow-up questions like "Only active ones" correctly apply a new filter to the previous entity type without the user repeating the subject.

**Independent Test**: Two sequential POSTs sharing the same `conversationId` — first "Show customers from India", then "Only active ones" — produce a second response filtering by both `country=India` AND `status=Active`.

### Implementation

- [X] T030 Implement `ConversationRepository.cs` in `src/DatabaseAssistant.Infrastructure/Repositories/` — `CreateAsync` inserts a new `Conversation` row; `AppendMessageAsync` inserts a `ConversationMessage` with auto-incremented `SequenceNumber`; `GetMessagesAsync` returns all messages for a conversation ordered by `SequenceNumber`; `MarkExpiredAsync` sets `IsExpired=true` for rows where `LastActiveAt < threshold`
- [X] T031 Implement `ConversationService.cs` in `src/DatabaseAssistant.Application/Services/` — `GetOrCreateAsync(conversationId?)` creates new if null or not found; `AppendUserMessageAsync` and `AppendAssistantMessageAsync` store JSON-serialised Anthropic content blocks in `Content` column; `LoadHistoryAsync` deserialises stored messages back to Anthropic `IReadOnlyList<Message>` format for Claude
- [X] T032 Update `AgentService.cs` in `src/DatabaseAssistant.Application/Agents/` — before sending to Claude, call `ConversationService.LoadHistoryAsync(conversationId)` and prepend messages to the `messages[]` array; after receiving Claude's final answer, call `ConversationService.AppendAssistantMessageAsync`; include full tool_use + tool_result turns in stored history so Claude can see prior reasoning
- [X] T033 Update `ChatController.cs` in `src/DatabaseAssistant.Api/Controllers/` — create or load conversation via `ConversationService.GetOrCreateAsync`; pass `conversationId` to `AgentService`; return `conversationId` in `ChatResponse` (new or existing)
- [X] T034 Add `GET /api/chat/{conversationId}/history` endpoint to `ChatController.cs` — loads messages via `ConversationService`, returns `ConversationHistory` response with role + content + timestamp per message
- [X] T035 [P] Add `DELETE /api/chat/{conversationId}` endpoint to `ChatController.cs` — marks conversation expired via `ConversationService`; returns 204 No Content
- [X] T036 Implement `ConversationExpiryService.cs` in `src/DatabaseAssistant.Application/Services/` as `BackgroundService` — runs every 15 minutes; calls `ConversationRepository.MarkExpiredAsync` for conversations with `LastActiveAt < UtcNow - 24h`; register in `Program.cs` via `services.AddHostedService<ConversationExpiryService>()`
- [X] T037 Register `ConversationRepository` and `ConversationService` in `Program.cs`; confirm `ConversationDbContext` migration runs at startup

**Checkpoint**: POST first message, capture `conversationId`. POST second message with same `conversationId` using a vague follow-up. Verify Claude's second answer reflects combined filters from both turns. GET `/api/chat/{id}/history` returns both turns.

---

## Phase 5: User Story 3 — Business-Aware Terminology (Priority: P1)

**Goal**: Asking "Show premium customers" resolves the business rule (`TotalPurchaseAmount > 100,000`) via RAG-injected context — not hardcoded logic.

**Independent Test**: POST `{ "message": "Show premium customers" }` — verify answer returns only the 10 premium customers from seed data and `sources[0].document == "customers.md"`.

### Implementation

- [X] T038 Author `knowledge/customers.md` — document `Customer` entity description, all field business meanings, `CustomerStatus` values (Active/Inactive/Suspended), and the **Premium Customer** business rule (`TotalPurchaseAmount > 100,000`); follow the format defined in research.md Knowledge Document Format section
- [X] T039 [P] Author `knowledge/orders.md` — document `Order` entity, `OrderStatus` lifecycle (Pending→Confirmed→Shipped→Delivered/Cancelled), `TotalAmount` meaning, relationship to Customer
- [X] T040 [P] Author `knowledge/business-rules.md` — document cross-entity rules: premium customer definition, high-value order threshold, active vs inactive customer purchasing rules
- [ ] T041 Implement `QdrantKnowledgeStore.cs` in `src/DatabaseAssistant.Infrastructure/VectorStore/` — `IndexDocumentAsync(name, chunks[])` upserts chunk embeddings to Qdrant collection `db_knowledge`; `SearchAsync(query, topK=3)` performs cosine-similarity search and returns matching `KnowledgeSource` records; use `Qdrant.Client` SDK; embeddings generated via configured embedding provider (Anthropic Voyage or Azure OpenAI from `appsettings.json`)
- [ ] T042 Implement `KnowledgeIndexer.cs` in `src/DatabaseAssistant.Infrastructure/VectorStore/` — reads all `*.md` files from `knowledge/` directory, splits into paragraph-level chunks (300–500 tokens), calls `QdrantKnowledgeStore.IndexDocumentAsync`; wire as CLI command: if `args.Contains("--seed-knowledge")` in `Program.cs`, run indexer and exit
- [ ] T043 Update `AgentService.cs` in `src/DatabaseAssistant.Application/Agents/` — before building the Claude request, call `QdrantKnowledgeStore.SearchAsync(userMessage, topK=3)`; if results found, inject as `## Business Context\n{excerpts}` section in Claude system prompt; attach matching `KnowledgeSource` records to `ChatResponse.sources`
- [ ] T044 Register `QdrantKnowledgeStore` and `KnowledgeIndexer` in `Program.cs`; add `Qdrant` settings binding; run `dotnet run --seed-knowledge` to index documents

**Checkpoint**: Run `dotnet run --seed-knowledge`. Then POST `{ "message": "Show premium customers" }`. Verify response lists exactly the 10 premium customers from seed data and `sources` array is non-empty.

---

## Phase 6: User Story 4 — Secure Data Access Control (Priority: P2)

**Goal**: Users see only data their role permits. `TotalPurchaseAmount` is hidden from `BasicUser`; visible to `SalesManager` and `Admin`. Access-denied returns a clear message, not an error stack.

**Independent Test**: POST with `BasicUser` JWT — customer results must not contain `TotalPurchaseAmount`. POST with `SalesManager` JWT — same query includes `TotalPurchaseAmount`. POST for an entity the user has no access to — response returns `"error": "ACCESS_DENIED"`.

### Implementation

- [ ] T045 Create `IPermissionService.cs` in `src/DatabaseAssistant.Domain/Interfaces/` — `EnsureAccess(string userId, string entity, IEnumerable<string> requestedFields, IEnumerable<string> userRoles)` returns `PermissionResult` (Allowed / Denied with reason); create `FieldAccessPolicy` config model in `src/DatabaseAssistant.Domain/`
- [ ] T046 Implement `PermissionService.cs` in `src/DatabaseAssistant.Application/Services/` — loads `FieldAccessPolicies` from `IOptions<FieldAccessPoliciesConfig>`; checks entity-level access (entity present in config); checks field-level access (restricted fields only returned if user role is in allowed-roles list); returns `PermissionResult`
- [ ] T047 Bind `FieldAccessPolicies` config section in `Program.cs` using `services.Configure<FieldAccessPoliciesConfig>(...)` from `appsettings.json`
- [ ] T048 Update `CustomerSearchTool.cs` — before calling `CustomerService`, call `IPermissionService.EnsureAccess(userId, "Customer", requestedFields, roles)`; if denied return `{ "error": "ACCESS_DENIED", "message": "..." }` as tool result; if allowed, pass permitted fields list to `CustomerService` for projection
- [ ] T049 [P] Update `OrderSearchTool.cs` — same permission check for `Order` entity
- [ ] T050 [P] Update `CustomerCountTool.cs` — permission check before count query
- [ ] T051 [P] Update `OrderCountTool.cs` — permission check before count query
- [ ] T052 Update `CustomerService.cs` — accept `allowedFields` parameter; project `CustomerSummary` to include `TotalPurchaseAmount` only when field is in `allowedFields`
- [ ] T053 [P] Update `OrderService.cs` — same field projection for `TotalAmount`
- [ ] T054 Add rate limiting in `Program.cs` using `Microsoft.AspNetCore.RateLimiting` — fixed window policy: 10 requests per minute per authenticated user (`userId` claim); return 429 with `{ "error": "RATE_LIMITED", "retryAfterSeconds": 5 }` on breach
- [ ] T055 Add system prompt instruction to `AgentService.cs` — append "Answer ONLY using data returned by tools. Never include raw database table names, schema names, SQL syntax, or internal field names in your response." to the Claude system prompt

**Checkpoint**: Test with two different JWT tokens: (1) `BasicUser` role — customer result has no `TotalPurchaseAmount`; (2) `SalesManager` role — same query includes `TotalPurchaseAmount`. Confirm rate limiter returns 429 after 10 rapid requests.

---

## Phase 7: User Story 5 — Aggregation and Summaries (Priority: P2)

**Goal**: Users can ask "How many customers per country?" or "What is total order value by status?" and get grouped summary answers, not raw lists.

**Independent Test**: POST `{ "message": "How many customers are in each country?" }` — response contains a country→count breakdown matching the seed data (7 countries). Tool used is `customer_aggregate`, not `customer_search`.

### Implementation

- [ ] T056 Add `GroupCountAsync(string groupByField, CustomerSearchFilter baseFilter)` to `ICustomerRepository.cs` and implement in `CustomerRepository.cs` — dynamically groups by the requested field (`Country`, `Status`) using EF Core `GroupBy`; returns `IEnumerable<(string Key, int Count)>`
- [ ] T057 [P] Add `GroupCountAsync` and `SumAsync(string sumField, OrderSearchFilter baseFilter)` to `IOrderRepository.cs` and implement in `OrderRepository.cs`
- [ ] T058 Implement `CustomerAggregationTool.cs` in `src/DatabaseAssistant.Application/Tools/` — `Name = "customer_aggregate"`; input schema: `{ group_by: "Country|Status", ...same filters as customer_search }`; calls `CustomerRepository.GroupCountAsync`; returns `{ "groups": [{"key": "India", "count": 5}, ...] }`
- [ ] T059 [P] Implement `OrderAggregationTool.cs` in `src/DatabaseAssistant.Application/Tools/` — `Name = "order_aggregate"`; supports `group_by` (Status) and `sum_field` (TotalAmount); returns group counts + sums
- [ ] T060 Register `CustomerAggregationTool` and `OrderAggregationTool` in DI in `Program.cs` — `ToolRegistry` auto-includes them in the Claude tools array

**Checkpoint**: POST "Count customers by country" — verify JSON response groups match expected 7-country distribution from seed data. POST "Total order value by status" — verify sums are mathematically correct.

---

## Phase 8: User Story 6 — Large Dataset Handling (Priority: P2)

**Goal**: Queries that could return massive result sets are automatically paginated, capped, and accompanied by metadata so users can navigate results without overwhelming the system.

**Independent Test**: POST a broad query ("Show all customers") — response includes `totalCount`, `page`, `pageSize` metadata. A second POST with `page=2` returns the next 100. A query matching >10,000 records returns a warning instead of data.

### Implementation

- [ ] T061 Add count-before-fetch guard to `CustomerService.cs` — call `CountAsync(filter)` first; if count > 10,000 return `CustomerSearchResult` with `Warning = "Result set too large. Add more filters."` and empty `Customers` list; if count > 0 and ≤ 10,000 proceed with paginated fetch
- [ ] T062 [P] Add same count-before-fetch guard to `OrderService.cs`
- [ ] T063 Add FluentValidation validators for `CustomerSearchFilter` in `src/DatabaseAssistant.Application/Validators/` — `PageSize` must be between 1 and 500; `CreatedBefore` must be ≥ `CreatedAfter` when both provided; validator called inside `CustomerSearchTool.ExecuteAsync` before service call
- [ ] T064 [P] Add FluentValidation validators for `OrderSearchFilter` in `src/DatabaseAssistant.Application/Validators/` — same range rules for `PageSize` and date ordering
- [ ] T065 Ensure `CustomerSearchResult` and `OrderSearchResult` records include `TotalCount`, `Page`, `PageSize`, `HasNextPage` fields — update service layer to populate all fields; update tool serialisation to include them in the JSON returned to Claude
- [ ] T066 Update `AgentService.cs` system prompt to include pagination instructions: "When results include pagination metadata, inform the user of the total count and offer to fetch the next page if `hasNextPage` is true."

**Checkpoint**: POST "Show all customers" (no filters) — verify response metadata shows `totalCount = 20`, `page = 1`, `pageSize = 100`, `hasNextPage = false`. POST same query with `page_size = 5` — verify `hasNextPage = true`. POST a query designed to exceed 10,000 (use a test with mocked repo returning count of 10,001) — verify warning is returned.

---

## Phase 9: Angular Frontend (US1–US6 UI)

**Goal**: Fully working chat UI in the browser, wired to the backend API, with conversation persistence and tool call visibility.

**Independent Test**: Open `http://localhost:4200`, type "Show customers from India", press send — results appear in the chat. Type "Only active ones" — second response filters correctly. Tool call summary is visible below the response.

### Implementation

- [ ] T067 Generate Angular chat feature module: create `src/app/chat/` folder with `chat.component.ts`, `chat.component.html`, `chat.component.css`, `chat.service.ts` using Angular CLI (`ng generate component chat/chat --standalone` and `ng generate service chat/chat`)
- [ ] T068 [P] Create TypeScript model interfaces in `frontend/src/app/shared/models/chat.models.ts` — `ChatRequest`, `ChatResponse`, `ToolCallSummary`, `KnowledgeSource`, `ConversationHistory`, `HistoryMessage` matching contracts/api.md TypeScript section exactly
- [ ] T069 [P] Create `AuthInterceptor` in `frontend/src/app/shared/auth/auth.interceptor.ts` — functional HTTP interceptor that reads JWT from `localStorage` (key: `auth_token`) and appends `Authorization: Bearer {token}` header to all requests to `/api/`; register in `app.config.ts`
- [ ] T070 Implement `ChatService` in `frontend/src/app/chat/chat.service.ts` — `sendMessage(request: ChatRequest): Observable<ChatResponse>` POSTs to `POST /api/chat`; `getHistory(conversationId: string): Observable<ConversationHistory>` GETs from `/api/chat/{id}/history`; stores and retrieves `conversationId` from `sessionStorage` (key: `conversation_id`); on new session auto-generates UUID for first request
- [ ] T071 Implement `ChatComponent` HTML in `frontend/src/app/chat/chat.component.html` — message list (`*ngFor` over messages), user messages right-aligned, assistant messages left-aligned with avatar; input textarea + send button; loading spinner shown while awaiting response; tool call summary collapsible section (`<details>`) below each assistant message; error banner for access-denied / timeout
- [ ] T072 Implement `ChatComponent` TypeScript in `frontend/src/app/chat/chat.component.ts` — `messages: DisplayMessage[]` array; `sendMessage()` calls `ChatService.sendMessage`, appends both user and assistant `DisplayMessage` entries; `isLoading` flag controls spinner; handles `HttpErrorResponse` (403 → access denied banner, 429 → rate limit banner, 500 → generic error)
- [ ] T073 Update `Program.cs` backend CORS policy to explicitly allow `http://localhost:4200` origin with `AllowAnyHeader` and `AllowAnyMethod` so Angular dev server requests succeed
- [ ] T074 Add a dev-mode test JWT endpoint `GET /api/auth/dev-token` to `ChatController.cs` (guarded by `if (env.IsDevelopment())`) that returns a signed JWT with `userId=dev-user` and `roles=[SalesManager]` — allows testing without a real identity provider

**Checkpoint**: `npm start` in `frontend/`. Open browser. Send "Show customers from India" — chat shows the response. Send "Only active ones" — second message uses context. Expand tool call summary — shows `customer_search | country=India, status=Active`. Clear `sessionStorage`, reload — starts a fresh conversation.

---

## Phase 10: Polish & Cross-Cutting Concerns

**Purpose**: Integration tests, security hardening, documentation finalisation.

- [ ] T075 [P] Write `tests/DatabaseAssistant.UnitTests/Tools/CustomerSearchToolTests.cs` — test that `CustomerSearchTool.ExecuteAsync` returns `INVALID_PARAMS` error when `pageSize > 500`; test that `PremiumOnly=true` filter is passed through to the repository; use `Moq` to mock `ICustomerRepository`
- [ ] T076 [P] Write `tests/DatabaseAssistant.UnitTests/Services/PermissionServiceTests.cs` — test `BasicUser` is denied `TotalPurchaseAmount` field; test `SalesManager` is allowed; test unknown entity returns denied; use `IOptions` mock for config
- [ ] T077 Write `tests/DatabaseAssistant.IntegrationTests/Fixtures/SqlServerFixture.cs` — Testcontainers `MsSqlContainer` setup; runs `03-create-tables.sql` and `05-seed-data.sql` against the container on startup; exposes connection string to test classes
- [ ] T078 [P] Write `tests/DatabaseAssistant.IntegrationTests/Repositories/CustomerRepositoryTests.cs` — integration test against Testcontainers SQL Server: verify `SearchAsync(country="India")` returns 5 customers; verify `premium_only=true` returns 2 India premium customers; verify `CountAsync` matches
- [ ] T079 [P] Write `tests/DatabaseAssistant.IntegrationTests/Api/ChatEndpointTests.cs` — `WebApplicationFactory<Program>` test; mock `AgentService`; POST to `/api/chat` with valid request returns 200 with `conversationId`; POST without `Authorization` header returns 401; POST with expired conversation returns new conversation
- [ ] T080 Add response-content validation in `AgentService.cs` — after Claude returns final answer, scan `answer` string for patterns indicating internal leakage (`dbo.`, `FROM `, `SELECT `, schema names from `appsettings.json`); if detected, replace answer with generic "I encountered an issue. Please rephrase your question."
- [ ] T081 [P] Review and finalise `specs/003-database-query-assistant/quickstart.md` — update step numbers, verify all connection strings match `04-create-logins.sql` credentials, confirm `--seed-knowledge` command works end-to-end
- [ ] T082 [P] Add OpenAPI XML doc comments to `ChatController.cs` — `<summary>`, `<param>`, `<response>` tags for all three endpoints so Swagger UI shows meaningful descriptions
- [ ] T083 [P] Run `06-verify.sql` against the local database and confirm output shows 20 Customers, 40 Orders, correct country distribution, and 10 premium customers — document any discrepancies

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately; T003 and T004 can run in parallel
- **Foundational (Phase 2)**: Depends on Phase 1 — BLOCKS all user story phases
- **US1 — Simple Entity Search (Phase 3)**: Depends on Phase 2 — first functional story, no story dependencies
- **US2 — Conversational Context (Phase 4)**: Depends on Phase 3 (AgentService must exist before it can be extended)
- **US3 — Business Terminology / RAG (Phase 5)**: Depends on Phase 3 (AgentService injection point), independent of US2
- **US4 — Secure Access Control (Phase 6)**: Depends on Phase 3 (tool pattern established); can run in parallel with US2/US3
- **US5 — Aggregation (Phase 7)**: Depends on Phase 3 (repository pattern); independent of US2/US3/US4
- **US6 — Large Dataset Handling (Phase 8)**: Depends on Phase 3 (service layer must exist to add guards)
- **Angular Frontend (Phase 9)**: Depends on Phase 3 (API contract fixed); can start in parallel once T001/T003 done
- **Polish (Phase 10)**: Depends on all phases being substantially complete

### User Story Dependencies

- **US1 (P1)**: No story prerequisites — pure foundation
- **US2 (P1)**: Extends AgentService from US1 — must follow US1
- **US3 (P1)**: Extends AgentService from US1 — can run in parallel with US2
- **US4 (P2)**: Adds permission layer to tools from US1 — can run after US1
- **US5 (P2)**: New tool type on top of US1 repositories — can run after US1
- **US6 (P2)**: Guards on services from US1 — can run after US1

### Within Each Phase

- Tasks marked `[P]` in the same phase target different files and have no shared dependencies — safe to implement concurrently
- Domain entities (T007/T008) → Interfaces (T009) → DB contexts (T012/T013) → Repositories → Services → Tools → Controller

---

## Parallel Example: Phase 3 (US1)

```
# These [P]-marked tasks can all be worked simultaneously:
T019  CustomerRepository
T020  OrderRepository              ← parallel with T019
T023  CustomerSearchTool           ← parallel with T019/T020 (uses interface, not impl)
T024  CustomerCountTool            ← parallel with T023
T025  OrderSearchTool              ← parallel with T023/T024
T026  OrderCountTool               ← parallel with T023/T024/T025

# Then sequentially (depend on tools + repos being complete):
T021  CustomerService              ← needs repository + tool to be functional
T022  OrderService
T027  AgentService (basic loop)    ← needs all tools registered
T028  ChatController
T029  DI registration
```

---

## Implementation Strategy

### MVP First (US1 Only — ~3 days solo)

1. Complete **Phase 1** (Setup) — ~2h
2. Complete **Phase 2** (Foundational) — ~4h
3. Complete **Phase 3** (US1: Simple Entity Search) — ~6h
4. **STOP AND VALIDATE**: `POST /api/chat "Show customers from India"` returns real data
5. Ship/demo MVP — Claude queries SQL Server without SQL exposure ✅

### Incremental Delivery

- Phase 3 → MVP with entity search
- Phase 4 → Add multi-turn memory
- Phase 5 → Add business terminology
- Phases 6/7/8 → Add security, aggregation, large-data safety
- Phase 9 → Add Angular UI
- Phase 10 → Harden and test

### Parallel Team Strategy (3 developers after Phase 2)

- **Dev A**: US1 (Phase 3) → US2 (Phase 4) in sequence
- **Dev B**: US3 (Phase 5) → US5 (Phase 7) in sequence
- **Dev C**: US4 (Phase 6) → US6 (Phase 8) → Angular (Phase 9) in sequence

---

## Notes

- `[P]` tasks target different files and have no shared write dependencies — safe to run in parallel
- `[Story]` label maps each task to the spec.md user story for traceability
- No raw SQL — EF Core parameterised queries only; never pass user input to `FromSqlRaw`
- Domain layer (`DatabaseAssistant.Domain`) must have zero NuGet dependencies (no EF Core, no Anthropic SDK)
- Commit after each phase checkpoint; run `dotnet build` before committing
- Test with both `BasicUser` and `SalesManager` JWTs when verifying Phase 6 (permission layer)
- Knowledge documents in `knowledge/` can be updated and re-indexed without code changes — update `customers.md` first for RAG testing

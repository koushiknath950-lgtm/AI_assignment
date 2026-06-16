# Quickstart: AI-Powered Database Query Assistant

**Phase 1 Output** | **Branch**: `003-database-query-assistant` | **Date**: 2026-06-12

---

## Prerequisites

- .NET 9 SDK
- Node.js 20+ and npm
- SQL Server 2022 (or Docker image `mcr.microsoft.com/mssql/server:2022-latest`)
- Qdrant (Docker image `qdrant/qdrant:latest`) — optional for v1 RAG features
- Anthropic API key

---

## Repository Layout

```
AI_assignment/
├── src/
│   ├── DatabaseAssistant.Api/           # .NET Web API entry point
│   ├── DatabaseAssistant.Application/   # Agent, Tools, Services
│   ├── DatabaseAssistant.Domain/        # Entities, Interfaces
│   └── DatabaseAssistant.Infrastructure/ # EF Core, Repos, Claude, Qdrant
├── frontend/                            # Angular app
├── tests/
│   ├── DatabaseAssistant.UnitTests/
│   └── DatabaseAssistant.IntegrationTests/
├── knowledge/                           # RAG documents
│   ├── customers.md
│   ├── orders.md
│   └── business-rules.md
└── specs/003-database-query-assistant/  # This feature's docs
```

---

## Configuration

### Backend (`src/DatabaseAssistant.Api/appsettings.Development.json`)

```json
{
  "ConnectionStrings": {
    "ReadOnlyConnection": "Server=localhost;Database=EnterpriseAssistant;User Id=db_assistant_reader;Password=R3ad0nly!Asst#2026;TrustServerCertificate=True;MultipleActiveResultSets=True;CommandTimeout=30",
    "AppConnection":      "Server=localhost;Database=EnterpriseAssistant;User Id=db_assistant_app;Password=App!Asst#2026Rw;TrustServerCertificate=True;MultipleActiveResultSets=True"
  },
  "Anthropic": {
    "ApiKey": "your-api-key-here",
    "Model": "claude-haiku-4-5-20251001"
  },
  "Qdrant": {
    "Host": "localhost",
    "Port": 6333,
    "CollectionName": "db_knowledge"
  },
  "Agent": {
    "MaxPageSize": 500,
    "DefaultPageSize": 100,
    "QueryTimeoutSeconds": 30,
    "MaxResultsBeforeWarning": 10000
  },
  "FieldAccessPolicies": {
    "Customer": {
      "DefaultAllowedFields": ["Id", "Name", "Country", "Status", "CreatedAt"],
      "RestrictedFields": {
        "TotalPurchaseAmount": ["SalesManager", "Admin"]
      }
    },
    "Order": {
      "DefaultAllowedFields": ["Id", "CustomerName", "Status", "OrderDate"],
      "RestrictedFields": {
        "TotalAmount": ["SalesManager", "Finance", "Admin"]
      }
    }
  }
}
```

> **Never commit real secrets** — use environment variables or user secrets (`dotnet user-secrets`) in development.

### Environment Variables (alternative)

```bash
ANTHROPIC__APIKEY=sk-ant-...
CONNECTIONSTRINGS__READONLYCONNECTION="Server=...;..."
CONNECTIONSTRINGS__APPCONNECTION="Server=...;..."
```

---

## Local Development Setup

### 1. Start Infrastructure

**If using a local SQL Server** (already running on `localhost:1433` with `sa / Welcome@123`):

```bash
# Verify connectivity
sqlcmd -S localhost -U sa -P "Welcome@123" -C -Q "SELECT @@VERSION"
```

**If using Docker**:

```bash
docker run -e ACCEPT_EULA=Y -e SA_PASSWORD="Welcome@123" \
  -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest

# Qdrant (optional for RAG)
docker run -p 6333:6333 qdrant/qdrant:latest
```

### 2. Create Database and Tables

Run the SQL scripts in order (PowerShell):

```powershell
$scripts = @(
  'database\01-create-database.sql',
  'database\02-create-schemas.sql',
  'database\03-create-tables.sql',
  'database\04-create-logins.sql',
  'database\05-seed-data.sql',
  'database\06-verify.sql'
)
foreach ($s in $scripts) {
  Write-Host "Running $s ..."
  sqlcmd -S localhost -U sa -P "Welcome@123" -C -i $s -b
}
```

Or via bash / WSL:

```bash
for f in database/0{1..6}-*.sql; do
  sqlcmd -S localhost -U sa -P "Welcome@123" -C -i "$f" -b
done
```

`06-verify.sql` output should show **20 Customers** and **40 Orders**.

### 3. Apply EF Core Migrations (conversation tables)

The `chat` schema tables are managed by EF Core migrations (separate from the hand-crafted `dbo` tables above):

```bash
cd src/DatabaseAssistant.Api
dotnet ef database update --context ConversationDbContext
```

### 4. Seed Knowledge Documents (RAG indexing)

```bash
cd src/DatabaseAssistant.Api
dotnet run --seed-knowledge
# This indexes all files in /knowledge into Qdrant
```

### 5. Run Backend

```bash
cd src/DatabaseAssistant.Api
dotnet run
# API available at https://localhost:7001
# Swagger UI at https://localhost:7001/swagger
```

### 6. Run Frontend

```bash
cd frontend
npm install
npm start
# App available at http://localhost:4200
```

---

## First Query (via Swagger or curl)

First, obtain a test JWT (see Swagger `/api/auth/test-token` endpoint in development mode):

```bash
curl -X POST https://localhost:7001/api/chat \
  -H "Authorization: Bearer {your-jwt-token}" \
  -H "Content-Type: application/json" \
  -d '{ "message": "Show customers from India" }'
```

Expected response:
```json
{
  "conversationId": "new-guid-here",
  "answer": "I found X customers from India. Here are the results...",
  "toolCalls": [{ "toolName": "customer_search", "inputSummary": "country=India" }],
  "sources": []
}
```

Follow-up (using the returned `conversationId`):
```bash
curl -X POST https://localhost:7001/api/chat \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{ "conversationId": "guid-from-above", "message": "Only created this year" }'
```

---

## Running Tests

```bash
# Unit tests
dotnet test tests/DatabaseAssistant.UnitTests

# Integration tests (requires Docker for SQL Server)
dotnet test tests/DatabaseAssistant.IntegrationTests

# All tests
dotnet test
```

---

## Adding a New Tool

1. Create a class in `DatabaseAssistant.Application/Tools/` implementing `IAiTool`
2. Define input/output record types
3. Register in DI (`services.AddScoped<IAiTool, YourNewTool>()`)
4. The `ToolRegistry` auto-discovers all `IAiTool` registrations and includes the tool in Claude's tools array

---

## Knowledge Document Update

1. Edit or add a `.md` file in `/knowledge/`
2. Re-run the seed command: `dotnet run --seed-knowledge`
3. New embeddings are indexed; old chunks for the same document are replaced

No code changes or redeployment required for knowledge updates.

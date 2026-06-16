# Data Model: AI-Powered Database Query Assistant

**Phase 1 Output** | **Branch**: `003-database-query-assistant` | **Date**: 2026-06-12

---

## Domain Entities

### Customer

Represents a business customer in the enterprise database.

| Field | Type | Constraints | Business Meaning |
|-------|------|-------------|-----------------|
| Id | Guid (PK) | NOT NULL | Unique identifier |
| Name | string | NOT NULL, max 200 | Customer display name |
| Country | string | NOT NULL, max 100 | ISO country name |
| Status | CustomerStatus (enum) | NOT NULL | ACTIVE = can purchase; INACTIVE = suspended |
| Email | string | max 320 | Contact email address |
| TotalPurchaseAmount | decimal | NOT NULL, default 0 | Lifetime total spend; used for premium calculation |
| CreatedAt | DateTimeOffset | NOT NULL | Date of record creation |
| UpdatedAt | DateTimeOffset | NOT NULL | Date of last modification |

**Business Rule — Premium Customer**: `TotalPurchaseAmount > 100,000`

**Status Enum**:
```
CustomerStatus { Active = 1, Inactive = 2, Suspended = 3 }
```

**EF Core Table**: `Customers` (schema: `dbo`)

---

### Order

Represents a customer order.

| Field | Type | Constraints | Business Meaning |
|-------|------|-------------|-----------------|
| Id | Guid (PK) | NOT NULL | Unique order identifier |
| CustomerId | Guid (FK) | NOT NULL | Reference to Customer |
| Status | OrderStatus (enum) | NOT NULL | Order lifecycle state |
| TotalAmount | decimal | NOT NULL | Order monetary value |
| OrderDate | DateTimeOffset | NOT NULL | When order was placed |
| DeliveryDate | DateTimeOffset? | nullable | Actual/expected delivery date |
| CreatedAt | DateTimeOffset | NOT NULL | Record creation time |

**Status Enum**:
```
OrderStatus { Pending = 1, Confirmed = 2, Shipped = 3, Delivered = 4, Cancelled = 5 }
```

**EF Core Table**: `Orders` (schema: `dbo`)

---

## Conversation Memory Entities

### Conversation

Tracks a user's query session for context-aware follow-up.

| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| Id | Guid (PK) | NOT NULL | Client-supplied or auto-generated |
| UserId | string | NOT NULL, max 128 | Identity from JWT claim |
| CreatedAt | DateTimeOffset | NOT NULL | Session start time |
| LastActiveAt | DateTimeOffset | NOT NULL | Updated on each message; used for TTL |
| IsExpired | bool | NOT NULL, default false | Soft-delete for expired sessions |

**EF Core Table**: `Conversations` (schema: `chat`)

---

### ConversationMessage

One message turn in a conversation (user or assistant).

| Field | Type | Constraints | Notes |
|-------|------|-------------|-------|
| Id | Guid (PK) | NOT NULL | Auto-generated |
| ConversationId | Guid (FK) | NOT NULL | Parent conversation |
| Role | MessageRole (enum) | NOT NULL | User or Assistant |
| Content | string (nvarchar(max)) | NOT NULL | JSON-serialized content blocks |
| SequenceNumber | int | NOT NULL | Ordering within conversation |
| CreatedAt | DateTimeOffset | NOT NULL | Message timestamp |

**Role Enum**:
```
MessageRole { User = 1, Assistant = 2 }
```

**Content format**: JSON array of Anthropic content blocks (TextBlock, ToolUseBlock, ToolResultBlock), serialized as string. This preserves full conversation context for Claude.

**EF Core Table**: `ConversationMessages` (schema: `chat`)

---

## Application / AI Layer Models (not persisted)

### ChatRequest

Input from Angular frontend.

```json
{
  "conversationId": "string (GUID, optional - new conversation if absent)",
  "message": "string (user's natural language question)"
}
```

### ChatResponse

Response to Angular frontend.

```json
{
  "conversationId": "string",
  "answer": "string (Claude's natural language response)",
  "toolCalls": [
    {
      "toolName": "string",
      "inputSummary": "string (non-sensitive summary of what was queried)"
    }
  ],
  "sources": [
    {
      "document": "string (knowledge doc name, e.g. customers.md)",
      "excerpt": "string (relevant RAG chunk)"
    }
  ]
}
```

### CustomerSearchFilter

Input parameter model for `CustomerSearchTool`.

```csharp
public record CustomerSearchFilter(
    string? Name,
    string? Country,
    string? Status,       // maps to CustomerStatus enum
    DateOnly? CreatedAfter,
    DateOnly? CreatedBefore,
    bool? PremiumOnly,    // business rule shorthand
    int Page = 1,
    int PageSize = 100
);
```

### CustomerSearchResult

Output model from `CustomerSearchTool`.

```csharp
public record CustomerSearchResult(
    int TotalCount,
    int Page,
    int PageSize,
    IReadOnlyList<CustomerSummary> Customers,
    string? Warning   // non-null if results were capped
);

public record CustomerSummary(
    Guid Id,
    string Name,
    string Country,
    string Status,
    DateTimeOffset CreatedAt
    // TotalPurchaseAmount excluded from default view (permission-restricted)
);
```

### OrderSearchFilter

Input parameter model for `OrderSearchTool`.

```csharp
public record OrderSearchFilter(
    Guid? CustomerId,
    string? CustomerName,   // joined search
    string? Status,
    DateOnly? OrderDateFrom,
    DateOnly? OrderDateTo,
    decimal? MinAmount,
    int Page = 1,
    int PageSize = 100
);
```

### OrderSearchResult

```csharp
public record OrderSearchResult(
    int TotalCount,
    int Page,
    int PageSize,
    IReadOnlyList<OrderSummary> Orders,
    string? Warning
);

public record OrderSummary(
    Guid Id,
    string CustomerName,
    string Status,
    decimal TotalAmount,
    DateTimeOffset OrderDate
);
```

---

## Entity Relationships

```
Customer (1) ────── (*) Order
           │
           └── CustomerStatus (enum)

Conversation (1) ── (*) ConversationMessage
                          │
                          └── MessageRole (enum)
```

---

## Database Schemas

**Schema: `dbo`** — Business domain tables (enterprise database, read-only access for assistant)
- `dbo.Customers`
- `dbo.Orders`

**Schema: `chat`** — Conversation memory tables (application-owned, read/write)
- `chat.Conversations`
- `chat.ConversationMessages`

**Connection strings**:
- `ReadOnlyConnection` — `db_datareader` role only, bound to `dbo` schema, 30s timeout
- `AppConnection` — Read/write for `chat` schema (conversation memory) only

---

## EF Core DbContexts

### EnterpriseReadDbContext

- Targets `ReadOnlyConnection`
- Models: `Customer`, `Order`
- All entities configured with `.ToTable("...", "dbo")`
- No migrations (database is external/pre-existing)
- `UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)` on context

### ConversationDbContext

- Targets `AppConnection`
- Models: `Conversation`, `ConversationMessage`
- Owned by this application; migrations applied at startup
- Standard tracking (write operations needed for conversation state)

---

## Validation Rules

| Rule | Where enforced |
|------|----------------|
| PageSize between 1 and 500 | CustomerSearchFilter, OrderSearchFilter constructors + FluentValidation |
| CreatedBefore >= CreatedAfter | Filter validation in service layer |
| ConversationId must be valid GUID if provided | API controller model binding |
| Message must not be empty or whitespace | ChatRequest validation |
| UserId must be present in JWT | Middleware (before controller) |

---

## Field Access Policies (v1 static config)

Stored in `appsettings.json` under `FieldAccessPolicies`:

```json
{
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

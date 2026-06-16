# API Contracts: AI-Powered Database Query Assistant

**Phase 1 Output** | **Branch**: `003-database-query-assistant` | **Date**: 2026-06-12

---

## HTTP API (REST)

Base URL: `/api`

Authentication: Bearer JWT token required on all endpoints.

---

### POST /api/chat

Send a natural language message and receive an AI-generated answer.

**Request Headers**

| Header | Value |
|--------|-------|
| `Content-Type` | `application/json` |
| `Authorization` | `Bearer {jwt_token}` |

**Request Body**

```json
{
  "conversationId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "message": "Show customers from India"
}
```

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `conversationId` | string (GUID) | No | Existing conversation ID; omit to start a new conversation |
| `message` | string | Yes | User's natural language question; non-empty |

**Response 200 OK**

```json
{
  "conversationId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "answer": "I found 42 customers from India. Here are the first 10...",
  "toolCalls": [
    {
      "toolName": "customer_search",
      "inputSummary": "country=India, page=1, pageSize=10"
    }
  ],
  "sources": [
    {
      "document": "customers.md",
      "excerpt": "Customer Status: ACTIVE means the customer can make purchases."
    }
  ]
}
```

| Field | Type | Description |
|-------|------|-------------|
| `conversationId` | string (GUID) | The conversation ID (new or existing) |
| `answer` | string | Claude's natural language response |
| `toolCalls` | array | Summary of tools invoked (non-sensitive display info only) |
| `sources` | array | RAG knowledge chunks used to inform the response |

**Response 400 Bad Request**

```json
{
  "error": "VALIDATION_ERROR",
  "details": [
    { "field": "message", "message": "Message is required" }
  ]
}
```

**Response 401 Unauthorized**

```json
{
  "error": "UNAUTHORIZED",
  "message": "Bearer token is missing or invalid"
}
```

**Response 403 Forbidden**

```json
{
  "error": "ACCESS_DENIED",
  "message": "You do not have permission to access this data"
}
```

**Response 429 Too Many Requests**

```json
{
  "error": "RATE_LIMITED",
  "message": "Too many requests. Please wait before sending another message.",
  "retryAfterSeconds": 5
}
```

**Response 500 Internal Server Error**

```json
{
  "error": "INTERNAL_ERROR",
  "message": "An unexpected error occurred. Please try again."
}
```

---

### GET /api/chat/{conversationId}/history

Retrieve message history for a conversation.

**Path Parameters**

| Parameter | Type | Description |
|-----------|------|-------------|
| `conversationId` | GUID | Conversation identifier |

**Response 200 OK**

```json
{
  "conversationId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "messages": [
    {
      "role": "user",
      "content": "Show customers from India",
      "timestamp": "2026-06-12T10:00:00Z"
    },
    {
      "role": "assistant",
      "content": "I found 42 customers from India...",
      "timestamp": "2026-06-12T10:00:02Z"
    }
  ]
}
```

**Response 404 Not Found**

```json
{
  "error": "NOT_FOUND",
  "message": "Conversation not found or has expired"
}
```

---

### DELETE /api/chat/{conversationId}

End and delete a conversation (user-initiated cleanup).

**Response 204 No Content** — conversation deleted

**Response 404 Not Found** — conversation not found

---

## Tool Contracts (Internal — Claude ↔ Tool Registry)

These are the tool schemas registered with Claude. They are not HTTP endpoints; they define the function-calling interface used by the AI agent.

---

### Tool: `customer_search`

**Purpose**: Search and filter customers from the enterprise database.

**Input Schema**

```json
{
  "type": "object",
  "properties": {
    "name": {
      "type": "string",
      "description": "Customer name or partial name to search for (case-insensitive)"
    },
    "country": {
      "type": "string",
      "description": "Full country name (e.g., India, United States)"
    },
    "status": {
      "type": "string",
      "enum": ["Active", "Inactive", "Suspended"],
      "description": "Customer account status"
    },
    "created_after": {
      "type": "string",
      "format": "date",
      "description": "Filter customers created on or after this date (YYYY-MM-DD)"
    },
    "created_before": {
      "type": "string",
      "format": "date",
      "description": "Filter customers created on or before this date (YYYY-MM-DD)"
    },
    "premium_only": {
      "type": "boolean",
      "description": "When true, return only premium customers (total purchases > 100,000)"
    },
    "page": {
      "type": "integer",
      "minimum": 1,
      "default": 1,
      "description": "Page number for paginated results"
    },
    "page_size": {
      "type": "integer",
      "minimum": 1,
      "maximum": 500,
      "default": 100,
      "description": "Number of records per page"
    }
  },
  "required": []
}
```

**Output Schema (Success)**

```json
{
  "total_count": 42,
  "page": 1,
  "page_size": 100,
  "customers": [
    {
      "id": "string (GUID)",
      "name": "Acme Corp",
      "country": "India",
      "status": "Active",
      "created_at": "2026-01-15T00:00:00Z"
    }
  ]
}
```

**Output Schema (Warning — oversized result)**

```json
{
  "warning": "Result set exceeds limit. Please add more filters to narrow results.",
  "estimated_count": 12450
}
```

**Output Schema (Error)**

```json
{
  "error": "ACCESS_DENIED | TIMEOUT | INVALID_PARAMS",
  "message": "Human-readable description"
}
```

---

### Tool: `order_search`

**Purpose**: Retrieve orders from the enterprise database with filtering capabilities.

**Input Schema**

```json
{
  "type": "object",
  "properties": {
    "customer_id": {
      "type": "string",
      "format": "uuid",
      "description": "Filter orders for a specific customer by ID"
    },
    "customer_name": {
      "type": "string",
      "description": "Filter orders by customer name (partial match)"
    },
    "status": {
      "type": "string",
      "enum": ["Pending", "Confirmed", "Shipped", "Delivered", "Cancelled"],
      "description": "Order status filter"
    },
    "order_date_from": {
      "type": "string",
      "format": "date",
      "description": "Retrieve orders placed on or after this date (YYYY-MM-DD)"
    },
    "order_date_to": {
      "type": "string",
      "format": "date",
      "description": "Retrieve orders placed on or before this date (YYYY-MM-DD)"
    },
    "min_amount": {
      "type": "number",
      "description": "Minimum order total amount filter"
    },
    "page": {
      "type": "integer",
      "minimum": 1,
      "default": 1
    },
    "page_size": {
      "type": "integer",
      "minimum": 1,
      "maximum": 500,
      "default": 100
    }
  },
  "required": []
}
```

**Output Schema (Success)**

```json
{
  "total_count": 15,
  "page": 1,
  "page_size": 100,
  "orders": [
    {
      "id": "string (GUID)",
      "customer_name": "Acme Corp",
      "status": "Shipped",
      "total_amount": 15000.00,
      "order_date": "2026-03-10T00:00:00Z"
    }
  ]
}
```

---

### Tool: `customer_count`

**Purpose**: Count customers matching filters, without returning the full record list.

**Input Schema**: Same as `customer_search` (minus `page`/`page_size`)

**Output Schema**

```json
{
  "count": 42,
  "filters_applied": ["country=India", "status=Active"]
}
```

---

### Tool: `order_count`

**Purpose**: Count orders matching filters.

**Input Schema**: Same as `order_search` (minus `page`/`page_size`)

**Output Schema**

```json
{
  "count": 15,
  "filters_applied": ["status=Shipped", "order_date_from=2026-01-01"]
}
```

---

## Angular Frontend ↔ API Contract

The Angular `ChatService` communicates with the backend API using the models below.

**TypeScript models**:

```typescript
export interface ChatRequest {
  conversationId?: string;
  message: string;
}

export interface ChatResponse {
  conversationId: string;
  answer: string;
  toolCalls: ToolCallSummary[];
  sources: KnowledgeSource[];
}

export interface ToolCallSummary {
  toolName: string;
  inputSummary: string;
}

export interface KnowledgeSource {
  document: string;
  excerpt: string;
}

export interface ConversationHistory {
  conversationId: string;
  messages: HistoryMessage[];
}

export interface HistoryMessage {
  role: 'user' | 'assistant';
  content: string;
  timestamp: string;
}
```

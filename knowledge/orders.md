# Order Knowledge Document

## Entity Description

An **Order** represents a purchase transaction placed by a customer. Orders track what was purchased, the monetary value, and the fulfilment lifecycle.

## Fields

| Field | Business Meaning | Notes |
|-------|-----------------|-------|
| Id | Unique order identifier | Internal reference |
| CustomerId | Links the order to its customer | Use customer_name filter for name-based search |
| Status | Current stage in the order lifecycle | See Status Values below |
| TotalAmount | Monetary value of the order | May be restricted based on user role |
| OrderDate | Date and time the order was placed | Use for date-range filtering |
| DeliveryDate | Actual or expected delivery date | Null if not yet delivered |

## Status Values

| Status | Meaning |
|--------|---------|
| Pending | Order received but not yet confirmed |
| Confirmed | Order accepted and in preparation |
| Shipped | Order dispatched to the customer |
| Delivered | Order successfully received by the customer |
| Cancelled | Order was cancelled before or during fulfilment |

## Business Rules

### High-Value Order
An order is considered **high-value** when its `TotalAmount` exceeds **50,000**.

### Active Orders
Orders that are still in progress (not yet delivered or cancelled) have status `Pending`, `Confirmed`, or `Shipped`.

### Open Orders
"Open orders" or "outstanding orders" typically refer to orders with status `Pending` or `Confirmed` — i.e., not yet shipped.

## Relationships

- An Order belongs to exactly **one Customer** (via `CustomerId`)
- Use `customer_name` filter to search orders by the customer's company name
- Use `customer_id` filter when you know the exact customer identifier

## Common Query Patterns

- "Active orders" → `status=Pending` or `status=Confirmed` or `status=Shipped`
- "Orders placed this year" → `order_date_from=2026-01-01`
- "Orders for TCS" → `customer_name=Tata Consultancy Services`
- "Shipped orders in Q1 2026" → `status=Shipped, order_date_from=2026-01-01, order_date_to=2026-03-31`
- "Pending orders over 50,000" → `status=Pending, min_amount=50000`

# Business Rules Knowledge Document

## Overview

This document defines cross-entity business terminology and rules used by the enterprise. When a user asks a question using business terms, interpret them using these definitions before querying data.

---

## Customer Classifications

### Premium Customer
- **Definition**: A customer whose `TotalPurchaseAmount` exceeds **100,000**
- **Filter**: Use `premium_only=true` in the customer search tool
- **Usage**: "Show premium customers", "List VIP customers", "High-spend clients"

### Standard Customer
- **Definition**: A customer whose `TotalPurchaseAmount` is 100,000 or below
- **Filter**: Customers without `premium_only=true`

### Active Customer
- **Definition**: A customer with `Status = Active`
- **Usage**: "Active customers", "Customers who can order", "Enabled accounts"

### Inactive / Suspended Customer
- **Definition**: Customers with `Status = Inactive` or `Status = Suspended`
- **Usage**: "Inactive accounts", "Suspended customers", "Disabled clients"

---

## Order Classifications

### Open Order
- **Definition**: An order with status `Pending` or `Confirmed` — work not yet started on delivery
- **Usage**: "Open orders", "Unprocessed orders", "Orders awaiting confirmation"

### In-Progress Order
- **Definition**: An order with status `Confirmed` or `Shipped`
- **Usage**: "In-progress orders", "Orders being processed", "Orders being delivered"

### Completed Order
- **Definition**: An order with status `Delivered`
- **Usage**: "Completed orders", "Fulfilled orders", "Delivered orders"

### Cancelled Order
- **Definition**: An order with status `Cancelled`
- **Usage**: "Cancelled orders", "Void orders"

### High-Value Order
- **Definition**: An order with `TotalAmount` exceeding **50,000**
- **Usage**: "Large orders", "High-value transactions", "Big orders"

---

## Date Terminology

| Business Term | Interpretation |
|---------------|---------------|
| "This year" | `created_after=2026-01-01` |
| "Last year" | `created_after=2025-01-01, created_before=2025-12-31` |
| "This quarter" | Q1: Jan–Mar, Q2: Apr–Jun, Q3: Jul–Sep, Q4: Oct–Dec of current year |
| "Recent" | Last 30 days from today |
| "New customers" | Customers created within the last 90 days |

---

## Aggregation Terminology

| Business Term | Query Type |
|---------------|-----------|
| "How many" | Count query — use customer_count or order_count |
| "Total value" | Sum of TotalAmount across matching orders |
| "Breakdown by country" | Group customers by Country field |
| "Distribution by status" | Group by Status field |

---

## Relationships Summary

- **Customer → Orders**: One customer can have many orders
- **Premium status** is based on the customer's `TotalPurchaseAmount` across all time (not filtered to a date range)
- Order `TotalAmount` is the value of a single order; Customer `TotalPurchaseAmount` is the lifetime aggregate

---

## Ambiguous Terms — Ask for Clarification

If the user asks for "sales", "revenue", or "transactions" without specifying a date range, ask:
> "Which date range should I use for this query?"

If the user asks for "customers" without any filter, ask:
> "Should I filter by country, status, or another criteria? There may be a large number of results."

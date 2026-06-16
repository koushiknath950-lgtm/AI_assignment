# Customer Knowledge Document

## Entity Description

A **Customer** represents a business entity (company or individual) that has a commercial relationship with the enterprise. Customers are the primary subjects of sales and order activity.

## Fields

| Field | Business Meaning | Notes |
|-------|-----------------|-------|
| Id | Unique identifier for the customer | Internal reference, not shown to end users |
| Name | The customer's display name or company name | Used in all user-facing results |
| Country | The country where the customer is based | ISO country name (e.g., India, United States, Germany) |
| Status | Current account standing | See Status Values below |
| Email | Primary contact email address | May be restricted; not always returned |
| TotalPurchaseAmount | Cumulative lifetime spend across all orders | Used to calculate premium status |
| CreatedAt | Date the customer record was created | Used for date-range filters |

## Status Values

| Status | Meaning |
|--------|---------|
| Active | Customer is in good standing and can place orders |
| Inactive | Customer account has been deactivated; no new orders allowed |
| Suspended | Customer account is temporarily suspended pending review |

## Business Rules

### Premium Customer
A customer is classified as **premium** when their `TotalPurchaseAmount` exceeds **100,000** (one hundred thousand in the system's base currency).

Premium customers typically receive priority service and dedicated account management.

**Filter shorthand**: Use `premium_only=true` in the customer_search tool to retrieve only premium customers.

### Active Customer
Only customers with `Status = Active` can actively place new orders. When a user asks for "active customers," filter by `status=Active`.

## Relationships

- A Customer has **many Orders** (one-to-many relationship via `CustomerId` on the Order entity)
- Customer `TotalPurchaseAmount` is the sum of all associated Order amounts

## Common Query Patterns

- "Show customers from India" → `country=India`
- "Premium customers" → `premium_only=true`
- "Active customers" → `status=Active`
- "New customers this year" → `created_after=2026-01-01`
- "Inactive customers in Germany" → `country=Germany, status=Inactive`

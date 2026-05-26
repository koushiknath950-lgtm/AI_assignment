# Tool Schema Basics
<!-- session: 05-harness-part-2-tools-agents-plugins-permissions · estimated read: ~5 min -->

**What this covers:** What a Tool is from the agent's perspective, the four parts of a Tool schema, and the decision rule for built-in vs custom vs MCP Tools.

---

## What a Tool is

A Tool is a capability the agent can invoke. `Read` is a Tool. `Edit` is a Tool. `Bash` is a Tool. An MCP server's "query Jira ticket" is a Tool. From the agent's perspective, they all look identical: a named capability with a documented input shape.

Two properties matter:

- **Contract-first.** Every Tool has a schema — name, description, input shape, output shape. The agent matches its planned call against the schema. Schema mismatch means the call won't happen.
- **Execution is out-of-band.** When the agent decides to call a Tool, the harness executes the Tool's handler and returns the result to the agent. The agent doesn't run code; it *asks* the harness to.

---

## The four parts of a Tool schema

Every Tool — built-in, custom, or MCP — has the same four fields:

1. **`name`** — the identifier the agent uses to invoke the Tool. Stable. Unique within the tool set.
2. **`description`** — prose explaining what the Tool does and when to use it. This is what the agent reads when deciding whether to call the Tool.
3. **`input_schema`** — a JSON Schema (or equivalent) describing the arguments the Tool accepts. Required fields, types, enum values.
4. **`handler`** — the code that runs when the Tool is invoked. Takes the validated arguments, does work, returns a result.

A stripped-down example for a custom `search-tickets` Tool:

```json
{
  "name": "search_tickets",
  "description": "Search our internal ticket system for tickets matching a query. Use when the user references a ticket ID, a feature name, or asks about the status of a known issue.",
  "input_schema": {
    "type": "object",
    "properties": {
      "query": {
        "type": "string",
        "description": "Free-text query, ticket ID, or feature name."
      },
      "status": {
        "type": "string",
        "enum": ["open", "closed", "any"],
        "default": "any"
      }
    },
    "required": ["query"]
  }
}
```

The `handler` lives in code, not in the schema. The schema is what the agent sees; the handler is what runs.

---

## Why description is load-bearing

The Tool `description` is how the agent decides whether to use the Tool. It's the same discipline as the Skill `description` field: write it so a reader (or a model) can tell *when* to reach for this Tool without additional context.

Weak description:

> "Searches tickets."

Strong description:

> "Search our internal ticket system for tickets matching a query. Use when the user references a ticket ID, a feature name, or asks about the status of a known issue. Does not return ticket contents — use `get_ticket` for that."

What the strong version does:

- Names the action and domain.
- States trigger conditions ("when the user references…").
- Sets boundaries ("does not return contents").
- Points to a sibling Tool for the adjacent case.

The pattern repeats: whenever an agent-consumed field exists, write it like a search query.

---

## Built-in vs custom vs MCP

Three sources for Tools, with different trade-offs:

- **Built-in** — ship with the harness. `Read`, `Edit`, `Bash`, `Grep`, `Write`, `Glob`. Always present, well-tested, nothing to author.
- **Custom** — you write the schema and the handler. Full control, but you own the long tail: schema design, error handling, versioning, distribution.
- **MCP** — a standardized protocol for exposing Tools from an external server (covered in depth in the next session). Many Tools are already available as MCP servers (Slack, GitHub, Jira, Postgres, filesystem). You install the server; the Tools appear.

The decision rule:

1. Does a built-in Tool cover it? Use that.
2. Is there an MCP server that exposes what you need? Use that.
3. Only if neither covers it, author a custom Tool.

Custom Tools have a long tail — error handling, schema versioning, security review, maintenance. MCP usually wins the build-vs-use decision.

---

## Schema hygiene

When you do write a custom Tool, a few small rules save a lot of pain:

- **Make the required fields the minimum.** Everything else is optional with sensible defaults. Makes the agent's call easier to get right.
- **Use enums aggressively.** Any field with a small set of valid values should be an enum. Stops the agent from inventing values.
- **Document the failure modes.** The description should mention what happens on error. Does it throw? Return a status field? Agents handle failure better when the shape is predictable.
- **Return structured output.** JSON with named fields beats free-form strings. The agent (and the parent that reads the result) can parse reliably.

---

## Common mistakes

- **Vague `description`.** The Tool exists but the agent never reaches for it because the description doesn't match any request shape.
- **Broad `input_schema` with many optional fields.** The agent has to guess which fields to set. Small required surface + enums wins.
- **Silent errors.** The handler throws, the harness shows "error," the agent retries identically. Return structured errors the agent can reason about.
- **Rolling your own when MCP exists.** Check the MCP registry before authoring a custom Tool.

---

## Key Takeaways

- A Tool has four parts: `name`, `description`, `input_schema`, `handler`. The first three are what the agent sees and reasons about; the handler runs when called.
- The `description` is the match key — write it so the agent can tell *when* to use the Tool and *when not to*. Name the trigger conditions and the boundaries.
- Default order: built-in → MCP → custom. Custom Tools carry a long tail of schema, error, and version maintenance. MCP usually wins the build-vs-use trade.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Tool use (function calling)** — JSON schema contract for tools · https://docs.anthropic.com/en/docs/build-with-claude/tool-use
- **OpenAPI specification** — analogous mental model for tool contracts · https://spec.openapis.org/oas/latest.html
- **Model Context Protocol — tool specification** — MCP's tool schema (covered next session) · https://modelcontextprotocol.io/specification

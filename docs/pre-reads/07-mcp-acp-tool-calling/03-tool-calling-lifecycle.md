# Tool-Calling Lifecycle
<!-- session: 07-mcp-acp-tool-calling · estimated read: ~5 min -->

**What this covers:** The five stages every tool call passes through, the failure modes that happen at each stage, and the debug approach that lets you fix tool-call problems in minutes instead of hours.

---

## The five stages

Every tool call — built-in tool, custom tool, MCP tool — passes through the same five stages:

```
   ┌──────────┐   ┌──────────┐   ┌──────────┐   ┌──────────┐   ┌──────────┐
   │   1.     │   │   2.     │   │   3.     │   │   4.     │   │   5.     │
   │  Agent   │ → │  Schema  │ → │ Permission│ → │  Server  │ → │  Result  │
   │ decides  │   │ validation│   │  check   │   │  invoke  │   │  return  │
   └──────────┘   └──────────┘   └──────────┘   └──────────┘   └──────────┘
```

1. **Agent decides** to call a tool. It picks the tool name, constructs the arguments from its plan.
2. **Schema validation** — the harness checks the arguments against the tool's declared `input_schema`. Missing required fields, wrong types, or invalid enum values fail here.
3. **Permission check** — the harness consults your allow/ask/deny rules. Allow runs silently; ask prompts; deny blocks.
4. **Server invocation** — for MCP tools, the client sends the call to the server and the server does the work. For built-in tools, the harness executes the handler directly.
5. **Result return** — the output comes back, the agent reads it, and incorporates it into its next step.

When a tool call "fails," exactly one of these five stages is the culprit. Your job when debugging is to find which.

---

## Failure modes by stage

### Stage 1 — Agent decides (and doesn't)

The agent *didn't* call the tool when you expected it to. The call never happened.

Common causes:

- Tool isn't visible to the agent. MCP server not registered, Custom Agent's `tools:` frontmatter doesn't include it.
- Tool `description` is too vague — the agent didn't match it to the task.
- Agent chose a different approach (tried to do the work inline instead of calling a tool).

Debug check: ask the agent "which tools are available to you right now?" and "why did you not use `<tool_name>`?" If the tool isn't listed, the host-client link is broken. If it's listed but not chosen, the description is the issue.

### Stage 2 — Schema validation

The agent called the tool, but the arguments were wrong shape. The harness rejects the call before it reaches the server.

Common causes:

- Required field missing (agent didn't know it was required).
- Wrong type (string where number expected).
- Invalid enum value.

Debug check: read the tool's `input_schema`. Compare against what the agent sent. Often the fix is a clearer `description` or a tighter enum so the agent can't misuse it.

### Stage 3 — Permission check

The call is valid, but your permission config blocked it (or the prompt was denied).

Common causes:

- Tool is in `deny`.
- Tool is in `ask` and you (or a teammate) denied the prompt.
- The pattern in the permission rule doesn't match the actual tool name (easy with MCP tools named `mcp__server__tool`).

Debug check: read the permission rules. Search for patterns matching the tool name. Confirm allow/ask/deny assignment is what you expected.

### Stage 4 — Server invocation

The call reached the server; the server failed.

Common causes:

- Auth error (token expired, wrong scopes).
- Network error (server unreachable, DNS, firewall).
- Server-side error (rate limit, API 500, bad input the schema didn't catch).
- Server crashed (stdio server died; child process exited).

Debug check: run the equivalent call *manually*, outside the agent. `curl` the GitHub API with your token; `psql` your database with your creds. If it fails outside the agent, it's a server/auth issue, not an MCP issue.

### Stage 5 — Result return

The server returned something, but the agent didn't use it correctly — or didn't use it at all.

Common causes:

- Server returned empty or null where content was expected (a valid-but-empty response, e.g., zero issues match the filter).
- Response shape differs from what the agent expected.
- The agent silently retried and moved on without incorporating the result.

Debug check: read the actual tool output in the agent's logs or trace. Compare to what the agent's next message claimed to do.

---

## The silent-failure problem

The single most common MCP debugging problem is *silent failure*: the agent decides the tool call "didn't quite work," retries it, retries again, and eventually gives up and moves on without telling you. The response to you sounds plausible — "I checked the issue and it's closed" — but no tool call succeeded. The agent is guessing.

Signs you're in silent-failure land:

- The agent's summary references specifics (issue number, file contents, DB row) but you can't find the tool call that produced them.
- Tool calls in the log are followed by error payloads you didn't see surfaced.
- The agent's output conflicts with reality.

The fix: *read the logs, not the summary*. The agent's final message is a summary that hides tool-call chatter. The logs show what really happened. If the log shows three failed calls and no successful one, the summary is hallucinated.

---

## The debug flow

When a tool call fails, walk the five stages top-down:

1. **Is the tool visible to the agent?** Check server registration, Custom Agent tool lists. If no, fix config.
2. **Did the agent call it?** Check logs for tool-use messages. If no, check `description` and retry with a more explicit prompt.
3. **Did schema validation pass?** Check for "invalid input" errors. If no, look at the tool's schema vs what was sent.
4. **Did permissions allow it?** Check permission config. If no, adjust allow/ask/deny.
5. **Did the server error?** Reproduce the call manually outside the agent. If no, fix auth, scope, or server config.
6. **Did the result come back correctly?** Read the tool's actual output in the log. If no, the server is returning unexpected shapes.

This sequence finds the problem faster than "try things and re-prompt." Re-prompting almost never fixes an MCP issue — the issue is almost always in config or auth.

---

## A useful habit

Keep verbose MCP logging on *during debugging* and off otherwise. Most MCP servers and hosts have a verbose mode that logs every request and response. When something's wrong, you want it on. When things work, you want it off — the log noise pollutes later debugging.

Make it a one-keystroke toggle in your environment — an env var or a `--debug` flag — so you can flip it fast.

---

## Key Takeaways

- Every tool call passes through five stages: **agent decides → schema validation → permission check → server invocation → result return**. When a call fails, exactly one stage is the culprit — identify it before you re-prompt.
- Silent failure is the default failure mode: the agent retries, gives up, and summarizes as if the call worked. Trust the logs, not the summary. If the log shows no successful call, the agent is guessing.
- When debugging, reproduce the call manually outside the agent. If `curl` to the same API with the same token works, the problem is in the host/client/permission layer; if it fails, the problem is auth or the server.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Tool use (function calling)** — lifecycle from the API side · https://docs.anthropic.com/en/docs/build-with-claude/tool-use
- **MCP specification — tool invocation** — the protocol-level view · https://modelcontextprotocol.io/specification

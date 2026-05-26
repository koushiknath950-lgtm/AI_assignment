# MCP 101: A Primer
<!-- session: 07-mcp-acp-tool-calling · estimated read: ~10 min -->

**What this covers:** What MCP is, the three roles (host, client, server) that describe every MCP setup, how it differs from the other primitives you've already learned (Plugins, Skills, Custom Tools), and why "MCP server" is the thing you install most often.

---

## What MCP is

MCP — the **Model Context Protocol** — is a standardized wire protocol for **agent ↔ tools** communication. Before MCP, every AI tool integration was bespoke: each editor had its own way of letting an agent call GitHub, each agent had its own way of letting a user plug in a filesystem. After MCP, any MCP-aware agent can use any MCP server, the same way any USB device works in any USB port.

Two properties matter:

- **Standardized.** One protocol. Any compliant host can talk to any compliant server.
- **Capability-first.** MCP exposes *what an agent can do* — list tools, invoke tools, fetch resources, sample text. It does not dictate *how the agent thinks*.

The mental model: MCP is USB-C for agents. Plug in a server, the agent sees new capabilities.

---

## The three roles

Every MCP setup has three roles. You'll debug by identifying which role is broken.

### Host

The **host** is the runtime where your agent lives — Claude Code, Cursor, Claude Desktop, a CLI agent you built. The host is where the model runs and where tool calls originate.

Examples:

- Claude Code is a host.
- Cursor is a host.
- A custom agent you build using the Anthropic SDK with MCP support is a host.

### Client

The **client** is the connector *inside the host* that speaks MCP to servers. It's the thing that sends `tools/list` and `tools/call` messages over the wire. You rarely interact with the client directly — the host wraps it for you.

Think of the client as the USB port: you don't manipulate it, but when the light doesn't come on, it's where you start looking.

### Server

The **server** is the thing that exposes the tools. It's a separate process (usually) that implements the MCP protocol and says "I provide these tools; here are their schemas; call them with these arguments."

Examples you'll encounter:

- **GitHub MCP server** — exposes `get_issue`, `list_pull_requests`, `create_issue`, `comment_on_pr`.
- **Filesystem MCP server** — exposes `read_file`, `list_directory`, `write_file`.
- **Postgres MCP server** — exposes `query`, `list_tables`, `get_schema`.
- **Slack MCP server** — exposes `post_message`, `list_channels`, `read_thread`.

You'll spend most of your MCP time *consuming* these servers — installing them, configuring them, giving them tokens — rather than authoring your own. Authoring is a Specialist-track topic.

---

## Debugging with the three roles

When a tool call fails, the first question is: *which role is broken?*

- **Host** — the agent never even tried to call the tool. Often a permissions or tool-visibility issue.
- **Client** — the host tried, but the client couldn't reach the server. Config or network.
- **Server** — the client reached the server, but the server errored or returned an empty result. Usually auth, scope, or bad arguments.

Knowing which role failed saves you from generic "the model is broken" debugging. (More on the lifecycle in Pre-read 3.)

---

## How MCP compares to the other primitives

Four terms get confused daily. One comparison resolves most of it:

| Primitive | What it is | Example |
|---|---|---|
| **MCP server** | Standardized external capability the agent calls | GitHub MCP, Postgres MCP |
| **Plugin** (Session 5) | Packaged bundle of Skills / Commands / Hooks / Agents / MCP *references* | `devlog-toolkit` |
| **Custom Tool** | Tool authored directly in the harness, no protocol | A one-off tool in your settings file |
| **Skill** (Session 4) | Progressive-disclosure playbook loaded on relevance | "write-migration" |

Rule of thumb:

- Need an **external capability** (GitHub, DB, filesystem, Slack)? → MCP.
- Need a **bundled workflow** to ship to teammates? → Plugin.
- Need **guided steps** for the agent to follow? → Skill.
- Need a **one-off tool** not worth standardizing? → Custom Tool. (Rare — usually MCP wins.)

A Plugin can *ship* MCP server config alongside Skills and Commands — but a Plugin is not MCP itself. MCP is the wire protocol; the Plugin is the distribution package.

---

## What MCP gives the agent

When an MCP server is installed and running, the agent gains access to:

- **Tools** — callable operations with JSON-schema inputs and outputs. "Get this issue," "list these files," "query this DB."
- **Resources** — readable content the server exposes. A config file, a dataset, a dashboard snapshot. The agent can read these without calling a tool.
- **Prompts** (optional) — pre-authored prompts the server suggests for specific workflows.

Most of your daily use will be tools. Resources are useful for context-heavy servers (like a big-data MCP that exposes query results as readable resources). Prompts are rare and tool-specific.

---

## Transport: stdio vs HTTP/SSE

MCP servers run in one of two modes:

- **stdio** — the server runs as a child process of the host. The host pipes JSON-RPC over stdin/stdout. Most local servers (filesystem, GitHub via a local binary) use this mode.
- **HTTP / Server-Sent Events** — the server runs as an HTTP service; the host connects over the network. Used for hosted servers and team-shared servers running on a server you manage.

The difference matters when debugging. stdio failures often mean "the child process crashed"; HTTP failures often mean "network or auth." You'll see both modes in the wild.

---

## Why MCP exists

Before MCP, every AI tool vendor faced the same three problems:

- **N×M integrations.** Every agent had to code a custom integration for every tool. New tool? Re-do for every agent. New agent? Re-do for every tool.
- **Inconsistent capabilities.** "Does this agent support GitHub?" had a different answer per agent, with different feature sets.
- **Fragmented auth and scoping.** Each integration had its own token model, its own scoping, its own security review.

MCP collapses that. Write one server, any MCP host uses it. Write one host, any MCP server works. Security reviews standardize. Team tooling stops being vendor-locked to one agent runtime.

The trade: MCP adds a protocol boundary. If the server's available capabilities don't cover your need, you can't reach through the protocol to hack it. That's usually a feature — the boundary is what makes the ecosystem work.

---

## Common MCP servers (install candidates for a services team)

- **GitHub** — issues, PRs, comments, actions. The session's hands-on uses this.
- **Filesystem** — read/write scoped to a directory. Useful when the agent needs to touch files outside the current project.
- **Postgres** (or your database of choice) — schema introspection, query, read-only by default.
- **Linear / Jira** — tickets, sprints, assignments.
- **Slack** — post messages, read threads. Useful for notifications from agent workflows.
- **Memory / vector-store servers** — durable memory across sessions; covered as part of Specialist tier.

For most app-dev teams in an IT services context, GitHub + Filesystem + your database is the 80% toolkit. Start there.

---

## Common mistakes

- **Installing MCP servers with default broad scopes.** Many servers accept tokens with full repo access by default. Scope down before the first call (Pre-read 5).
- **Treating MCP and Plugins as the same layer.** MCP is the protocol for reaching capabilities; Plugins are how you package and ship your configuration. Different layers, different jobs.
- **Authoring a Custom Tool when an MCP server already exists.** Always check the MCP registry (or the Awesome MCP Servers list) before you write your own.
- **Assuming every MCP failure is the server's fault.** Host, client, or server — narrow it down before you blame.

---

## Key Takeaways

- MCP is a standardized wire protocol for **agent ↔ tools**. Every MCP setup has three roles: **host** (agent runtime), **client** (connector inside the host), **server** (thing exposing tools). Know which role is breaking when you debug.
- MCP is not a replacement for Plugins, Skills, or Custom Tools — it's a different layer. MCP *reaches* external capabilities; Plugins *ship* bundles; Skills *guide* the agent. They compose.
- You'll mostly consume MCP servers, not author them. GitHub, Filesystem, Postgres, Linear, Slack cover the 80% case for an app-dev team. Always check the registry before writing your own.

---

## External References

> These links are supplementary — not required reading before the session.

- **Model Context Protocol — official site** — specification, host/client/server concepts, protocol overview · https://modelcontextprotocol.io
- **MCP specification** — the canonical protocol reference · https://modelcontextprotocol.io/specification
- **Anthropic — MCP introduction** — Anthropic's framing for MCP and why it exists · https://docs.anthropic.com/en/docs/mcp `[verify URL]`
- **Awesome MCP Servers** — community-maintained index of MCP servers · https://github.com/modelcontextprotocol/servers

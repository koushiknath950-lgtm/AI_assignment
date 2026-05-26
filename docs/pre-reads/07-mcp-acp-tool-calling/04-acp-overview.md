# ACP: Overview One-Pager
<!-- session: 07-mcp-acp-tool-calling · estimated read: ~10 min -->

**What this covers:** What ACP (Agent Client Protocol) is, how it differs from MCP, where you'll encounter it in the wild, and why "ACP vs MCP" is the wrong question.

---

## The one-sentence framing

- **MCP** answers: *how does an agent call tools?* — the **agent ↔ tools** boundary.
- **ACP** answers: *how does a client drive an agent?* — the **client ↔ agent** boundary.

Different boundaries. Different problems. They compose; they don't compete.

---

## What ACP is

ACP (Agent Client Protocol) is a standardized protocol for a *client* — typically an editor, IDE, or other UI — to drive an *agent* — Claude Code, Gemini CLI, a custom agent — through a uniform interface. The client doesn't need to know whether it's talking to Claude Code or a different agent; any ACP-compliant client can drive any ACP-compliant agent.

Two properties matter:

- **Client-agent uniformity.** An editor that implements ACP can run any ACP-compliant agent. A user picks their preferred agent; the editor doesn't care.
- **Bidirectional.** The client sends requests (edit this file, run this tool call); the agent sends updates (here's my plan, here's the result, I need approval for this).

The canonical implementation in the wild is Zed's integration — Zed can drive Claude Code or other agents through ACP, so the editor UI stays the same regardless of which agent runs underneath.

---

## The "which is which" table

| | MCP | ACP |
|---|---|---|
| **Boundary** | Agent ↔ tools | Client ↔ agent |
| **Who's on each side** | Agent runtime calls tool servers | Editor / IDE drives the agent |
| **What flows** | Tool calls + results | Prompts, file edits, plans, approvals |
| **Example** | Claude Code calls GitHub MCP | Zed drives Claude Code via ACP |
| **Goal** | Standardize *capabilities* across agents | Standardize *agents* across clients |
| **You mostly** | Install and configure servers | Pick an ACP-capable editor |

If you remember one thing: **MCP standardizes what an agent can do; ACP standardizes which agent drives your editor.**

---

## A concrete scenario

Imagine three setups:

**Setup 1 — no standards.** You use Cursor, which has its own proprietary agent. Your coworker uses Claude Code in a terminal. You can't swap editors without switching agents, and you can't swap agents without switching editors.

**Setup 2 — only MCP.** Both Cursor and Claude Code use MCP to reach tools. A GitHub MCP server you install is reachable from both. But the editor UI is still coupled to the agent — Cursor still has its own agent; Claude Code still runs in its own terminal.

**Setup 3 — MCP + ACP.** Zed (ACP client) drives Claude Code (ACP-compliant agent) which uses MCP servers (for GitHub, Postgres, filesystem). You can swap Zed for any other ACP editor; you can swap Claude Code for any other ACP agent. Tools (MCP servers) are reusable across all of it.

Setup 3 is the direction the ecosystem is moving. Today, most of you will be in Setup 2 — MCP is widespread; ACP is newer and less widely adopted.

---

## When you'll encounter ACP

The realistic places you'll see ACP this year:

- **Zed editor** — one of the earliest ACP clients; exposes a uniform UI for multiple agents.
- **Emerging IDE integrations** — editors that want to support multiple agent backends without maintaining N bespoke integrations.
- **Custom client builds** — teams that want to build their own editor UI on top of a choice of agents.

Places you probably *won't* see ACP:

- Claude Code CLI standalone (it's an agent; you're not driving it from another client).
- Cursor today (Cursor has its own integrated agent, not an ACP shell).
- A web app that calls the Anthropic API directly (that's neither a client↔agent nor agent↔tool scenario in the protocol sense).

ACP is a client-side concern. If you're not building a client, you mostly benefit from ACP by *having options* — you can change your editor later without rewriting your agent setup.

---

## Awareness, not authoring

This pre-read exists so you can:

- Recognize ACP when a colleague mentions it or a blog post references it.
- Correctly answer the "aren't ACP and MCP the same thing?" question. (They aren't.)
- Not panic if you need to evaluate an editor that advertises ACP support.

You are *not* expected to author an ACP-compliant agent or client in this curriculum. That's a Specialist-depth topic for teams actually building client tooling.

---

## Why both protocols exist

Two protocols feel like bureaucracy, but each exists because a different problem needed solving:

- **Before MCP**: every agent wrote bespoke integrations to every tool. N agents × M tools = N×M integrations.
- **Before ACP**: every client wrote bespoke integrations to every agent. N clients × M agents = N×M integrations.

Collapsing each boundary to a protocol reduces the combinatorics. Collapsing both boundaries lets you pick a client, pick an agent, pick tools — and the choices compose.

The trade: two protocols to learn instead of one. The payoff: software you can swap instead of lock-in you inherit.

---

## The "they compete" misconception

Every few months someone claims ACP and MCP are competing standards and you have to pick one. This is wrong. They sit at different boundaries and solve different problems. A mature stack uses *both*:

- MCP at the tool boundary — whatever tools you need.
- ACP at the client boundary — whatever editor you prefer.
- The agent sits in the middle, speaking both.

If someone frames them as competing, they've conflated the boundaries. Gently redraw the picture: client — agent — tools, with a protocol at each boundary.

---

## Where this ends up in your work

For the session, you'll install MCP (hands-on) and *acknowledge* ACP (awareness). The homework includes a short `docs/acp-awareness.md` — what ACP is, whether the team is using an ACP-capable editor today, and how ACP would apply if the team switched editors later. That's the right depth for this tier.

When your team one day evaluates Zed or another ACP-capable editor, you'll have the vocabulary ready. When a blog post claims ACP replaces MCP, you'll know to ignore it. That's the job of this pre-read.

---

## Common misconceptions

- **"ACP replaces MCP."** No. Different layers.
- **"If I'm using MCP I don't need ACP."** Technically true — MCP is independent of client. You'll benefit from ACP if and when you pick an ACP-capable editor.
- **"ACP is only for editors."** Mostly true today. The pattern could apply to any client-agent boundary (CI runners driving agents, chat UIs driving agents), but the main wave is editors.
- **"ACP is Zed-specific."** No. Zed is an early adopter, not the standard's owner. The protocol is intended to be editor-agnostic.

---

## Key Takeaways

- **ACP sits between client and agent; MCP sits between agent and tools.** Different boundaries, different protocols. They compose; they don't compete.
- You'll mostly *consume* both. MCP shows up when you install a capability server (GitHub, Postgres). ACP shows up when you use an ACP-capable editor (Zed today; more coming) that can drive multiple agents uniformly.
- Awareness is the goal at this tier — you should recognize ACP, distinguish it from MCP, and correct the "they compete" misconception. Authoring either protocol is a Specialist-depth topic.

---

## External References

> These links are supplementary — not required reading before the session.

- **Agent Client Protocol — site** — ACP spec and examples · https://agentclientprotocol.com `[verify URL]`
- **Zed — ACP integration announcement** — real-world use case for ACP · https://zed.dev/blog `[verify URL]`
- **Model Context Protocol — official site** — parallel standard at the tool boundary, for contrast · https://modelcontextprotocol.io

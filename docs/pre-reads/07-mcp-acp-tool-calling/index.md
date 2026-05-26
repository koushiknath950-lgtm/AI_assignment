# Session 07 — MCP, ACP & Tool Calling in Practice · Pre-Reads
<!-- source: ../../sessions/07-mcp-acp-tool-calling.md -->

**Send to learners:** 48 hours before the session
**Total estimated reading time:** ~40 min

---

## Pre-Reads

| # | Topic | File | Time |
|---|-------|------|------|
| 1 | MCP 101 primer | [01-mcp-101-primer.md](./01-mcp-101-primer.md) | ~10 min |
| 2 | GitHub MCP server README + installation guide | [02-github-mcp-server-setup.md](./02-github-mcp-server-setup.md) | ~10 min |
| 3 | Tool-calling lifecycle diagram | [03-tool-calling-lifecycle.md](./03-tool-calling-lifecycle.md) | ~5 min |
| 4 | ACP overview one-pager | [04-acp-overview.md](./04-acp-overview.md) | ~10 min |
| 5 | Reference: scoping a GitHub token to least privilege | [05-github-token-scoping.md](./05-github-token-scoping.md) | ~5 min |

---

## Reading Order

Read in the order listed. File 1 sets the mental model for the rest; File 2 is a hands-on install that depends on it; File 3 gives you the failure taxonomy you'll use during the session's break-and-debug block; File 4 distinguishes ACP from MCP so you can answer the common "aren't they the same?" question; File 5 is the quick reference for token scoping — skim it now, use it when creating the token.

---

## What to Bring to the Session

- A GitHub personal access token scoped to read issues/PRs and comment on them. Create it before the session using Pre-read 5. Do not commit it — use an env var.
- Claude Code (or Cursor) installed with MCP support, pointed at your sandbox repo.
- Session 5's review Custom Agent committed and working — the session wires GitHub MCP into it.

---

## External Reference Hub

A consolidated list of all external links from the individual pre-reads.

### MCP 101 primer
- **Model Context Protocol — official site** — specification, host/client/server concepts, protocol overview · https://modelcontextprotocol.io
- **MCP specification** — the canonical protocol reference · https://modelcontextprotocol.io/specification
- **Anthropic — MCP introduction** — Anthropic's framing for MCP and why it exists · https://docs.anthropic.com/en/docs/mcp `[verify URL]`
- **Awesome MCP Servers** — community-maintained index of MCP servers · https://github.com/modelcontextprotocol/servers

### GitHub MCP server README + installation guide
- **GitHub MCP server repo** — official install instructions and configuration reference · https://github.com/github/github-mcp-server `[verify URL]`
- **Anthropic — Claude Code MCP configuration** — how MCP servers are wired into Claude Code · https://docs.anthropic.com/en/docs/claude-code/mcp `[verify URL]`
- **GitHub — creating a personal access token** — token creation UI and scope reference · https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens

### Tool-calling lifecycle diagram
- **Anthropic — Tool use (function calling)** — lifecycle from the API side · https://docs.anthropic.com/en/docs/build-with-claude/tool-use
- **MCP specification — tool invocation** — the protocol-level view · https://modelcontextprotocol.io/specification

### ACP overview one-pager
- **Agent Client Protocol — site** — ACP spec and examples · https://agentclientprotocol.com `[verify URL]`
- **Zed — ACP integration announcement** — real-world use case for ACP · https://zed.dev/blog `[verify URL]`

### GitHub token scoping
- **GitHub — fine-grained personal access tokens** — scoping UI and repository restrictions · https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens#creating-a-fine-grained-personal-access-token
- **GitHub — scopes for OAuth apps and PATs** — reference table of all scopes · https://docs.github.com/en/apps/oauth-apps/building-oauth-apps/scopes-for-oauth-apps
- **NIST SP 800-53 AC-6 (Least Privilege)** — principle framing · https://csrc.nist.gov/projects/risk-management/sp800-53-controls

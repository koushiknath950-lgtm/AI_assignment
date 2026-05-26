# AI Governance at the Practitioner Level
<!-- session: 08-orchestration-cost-advanced · estimated read: ~5 min -->

**What this covers:** What "AI governance" actually means for a working developer (not a leader), the five habits that make up a practitioner's daily governance posture, and the incident-response basics you should know before you need them.

---

## Governance is not what you think it is

When most developers hear "AI governance," they picture a PDF written by a compliance team — policies, RACI matrices, approval workflows. That's *org-level* governance. It matters, but it's not your job as a practitioner.

**Practitioner-level governance is different.** It's the set of daily choices you make that either uphold or undermine the org's policy:

- Which tool you reach for.
- Which prompt you send.
- Which permission you allow.
- Which log you keep.
- What you do when something goes wrong.

Org policy only works if the person at the keyboard cooperates. That person is you. **Governance is your daily posture, not somebody else's document.**

This is the mindset shift: from "governance is Mastery's problem" → **"governance is the tools, models, permissions, and logs I choose today."**

---

## The five practitioner governance habits

### 1. Approved tools & models list — know before you prompt

Most client engagements have an *approved tools list*: which AI endpoints are authorized for which data classes on that project. Typical categories:

- Enterprise Claude / vendor-hosted Claude with signed DPA → approved for client code and internal docs.
- Personal free-tier accounts → approved for public learning only.
- Unknown MCP servers → approved only after security review.

**The practitioner rule:** before you paste client code into *any* tool, check the approved list. If the list doesn't exist, ask your tech lead. If nobody has answered, treat it as disapproved until they do.

The silent failure: dev uses a personal ChatGPT account to "just check a refactor" on a client file. Personal account has different retention, different training terms, different geography. That's a data-handling incident — caused by a tool-pick, not a malicious act.

---

### 2. Data classification before prompting

Every prompt carries data. Before you send it, classify the content:

| Class | Examples | Rule |
|---|---|---|
| Public | Open-source code, public docs, generic syntax questions | Any approved tool |
| Internal | Your team's shared code, internal process docs | Approved enterprise tools only |
| Confidential | Unreleased roadmaps, private architecture, internal credentials | Enterprise tools with signed DPA; redact secrets |
| Client-restricted | Client code, client data, client IP | Strictly the tool/endpoint the client authorized; no others |

**The quick check:** *"If the client's security lead saw this prompt tomorrow, would I be comfortable?"* If no → reclassify, redact, or pick a different tool.

Secrets, tokens, real customer PII, and production credentials should **never** appear verbatim in prompts — even to approved tools. Redact or stub them.

---

### 3. Audit trail as a daily artifact, not an afterthought

Regulated clients increasingly require evidence of *how* AI was used in delivery. The good news: if you follow this course, your audit trail is already forming — you just need to capture it.

The daily audit-trail sources:

- **The spec** (Session 6) — captures intent before code. Part of the PR.
- **The review-against-spec log** (Session 6) — captures what the agent produced vs what was asked. Part of the PR description.
- **The model-routing decision** (Session 8, Topic 2) — which model handled which task, committed in agent frontmatter or a routing doc.
- **The cost log** (Session 8, Topic 4) — token counts per task, stored in `docs/cost-log.md` or equivalent.
- **Permission denials** (Session 5) — when the harness blocked something, note it. It's a signal the guardrails worked.
- **Tool-call logs** for MCP actions (Session 7) — especially for destructive or outbound calls.

**The practitioner rule:** these artifacts belong in the PR description (or a linked doc), not in Slack DMs or nowhere. Build the habit before an audit makes you reconstruct it under pressure.

---

### 4. Permissions and allowlists as policy-in-code

Session 5 covered Permissions as a safety primitive. At the governance level, Permissions are how org policy becomes *executable code*. Examples:

- Org policy: "Never `git push --force` to main." → Enforced by a deny rule in the permissions config.
- Org policy: "No MCP writes to the shared infrastructure repo." → Enforced by scoping the MCP tool's write permissions.
- Org policy: "Agents cannot read `.env` files." → Enforced by a filesystem deny list.

Policy-as-document is optional. Policy-as-permissions *cannot be ignored* — the agent literally cannot perform the blocked action.

**The unattended rule:** background and scheduled agents (Topic 5) should always have *tighter* permissions than your interactive session. Nobody is watching; the guardrails have to do the job.

---

### 5. Shared Skills, Agents, and Plugins are governed, not personal

Anything you distribute at project or org scope — a shared Skill, a Custom Agent in `.claude/agents/`, a project plugin, an MCP configuration — is a supply-chain concern in miniature.

- **Review them like production code.** Open a PR, assign a reviewer, track changes.
- **Own them.** Put an owner in the frontmatter or CODEOWNERS.
- **Audit them periodically.** A Skill written six months ago that invokes a broadly-scoped tool is a risk the team forgot it was carrying.

A personal Skill on your laptop is your risk. A shared Skill in the org repo is everyone's risk.

---

## Incident response — the 10-minute plan

When something goes wrong — an agent exfiltrates data, commits to the wrong branch, runs a destructive command, racks up an unexpected bill — the first 10 minutes are decisive. Know this flow *before* you need it.

**Step 1 — Stop the agent.** Kill the session, revoke the task. Don't let it continue while you figure out the next step.

**Step 2 — Capture evidence.** Before anything else times out:
- Save the full transcript (prompts and responses).
- Save the tool-call log (what the agent actually did).
- Note the time, model used, and your tool/version.

**Step 3 — Revoke the credential.** If the agent used an API token, MCP server credential, git token, or any other secret — revoke it. Assume the worst; rotate anything touched.

**Step 4 — Notify.** Your tech lead, your security contact, your project's client-security lead if client data was involved. The reflex is to "figure it out and then tell someone." Don't. Tell someone now; figure it out with help.

**Step 5 — Contain.** Depending on the incident: revert the commit, close the PR, shut down the background agent, disable the scheduled job, put a hold on the affected repo.

**Step 6 — Document.** Even if the incident resolved in 10 minutes, write a one-page post-mortem. What happened, what worked, what didn't, one change to prevent recurrence. This is the artifact that improves your team's governance next time.

The most common practitioner-level incidents are mundane: a broad-permission background agent ran `rm -rf` in the wrong directory; an MCP server with write access hit the wrong repo; a prompt with client data went to a personal account by reflex. None require novelty to respond to — they require readiness.

---

## Endpoint and model-deprecation awareness

Governance also shows up in boring places:

- A model you route work to (Topic 2) gets deprecated. Unless you notice, your flow fails silently or falls back to a default that may violate a client constraint.
- An endpoint's region changes. If a client required EU-only data handling, you now have a compliance drift.
- A new model version changes output format. Your review agent (Session 5) may silently start approving or rejecting differently.

**The practitioner rule:** governance-literate developers subscribe to the vendor's release notes and scan them. You don't have to read every changelog — but when a model is retired or an endpoint moves, you want to know before your client does.

---

## The governance checklist (print this)

Run this over any AI-assisted flow you'll actually use on real work:

- [ ] **Tool class** — every tool in the flow is on the approved list for this project's data class.
- [ ] **Data class** — every prompt's content is classified; no client-restricted data is leaving the authorized endpoint.
- [ ] **Secrets hygiene** — no tokens, PII, or credentials in prompts; redacted or stubbed.
- [ ] **Permission scope** — unattended agents are scoped tighter than foreground; deny list blocks the destructive operations this flow doesn't need.
- [ ] **Audit artifacts** — spec, review log, model-routing note, cost log, tool-call log are captured in the PR (or linked).
- [ ] **Shared components** — any Skill, Agent, MCP config, or plugin used at org scope has an owner and has been reviewed.
- [ ] **Incident readiness** — you know who to notify and what to capture if something goes wrong.

Missing two or more? Fix before the flow ships.

---

## Common mistakes

- **"Governance is Mastery's problem."** The biggest practitioner anti-pattern. Daily choices are where policy becomes real.
- **Pasting client code into a personal or unapproved tool "just to check something."** Tool-pick incidents outnumber malicious incidents by a wide margin.
- **No audit artifacts in the PR.** "I reviewed it" is not evidence. The spec, routing note, and cost log *are* evidence.
- **Same permissions for foreground and background agents.** Background needs tighter. Always.
- **Treating shared Skills/Agents as personal.** Once it's distributed, it's governed — owner, review, audit.
- **Not knowing the 10-minute incident flow.** The moment you need it is the worst moment to learn it.

---

## Key Takeaways

- Practitioner-level AI governance is not a policy document — it's the **daily posture** of tool-pick, data-class, permission-scope, audit-trail, and incident-readiness choices. The person at the keyboard is where policy meets reality.
- Five habits cover ~80% of real-world governance risk: **approved tools list · data classification · audit artifacts in PRs · tight permissions (especially unattended) · shared components reviewed like production code.**
- Know the 10-minute incident response flow *before* you need it — stop, capture, revoke, notify, contain, document. Most incidents are mundane; readiness, not novelty, is what prevents them.

---

## External References

> These links are supplementary — not required reading before the session.

- **NIST AI Risk Management Framework (AI RMF 1.0)** — the reference framework most enterprise governance programs map to · https://www.nist.gov/itl/ai-risk-management-framework
- **OWASP Top 10 for LLM Applications** — the practitioner-accessible threat list for AI-integrated systems · https://genai.owasp.org/llm-top-10/
- **Anthropic — Usage policies** — what vendor terms allow and disallow · https://www.anthropic.com/legal/aup

# Client IP Hygiene: Rules of the Road
<!-- session: 01-foundations-responsibility · estimated read: ~5 min -->

**What this covers:** What counts as client IP in an IT-exports context, what must never enter a prompt, and how to use AI tools safely on client work without tripping contractual or regulatory wires.

---

## What "client IP" means here

In an India-based IT software exports context, "client IP" is broader than source code. Assume any of the following belongs to the client, not you:

- **Source code** checked out from a client repo — full or partial files, diffs, PR descriptions.
- **Customer data** — users, transactions, PII, financials, health records, identity documents.
- **Business logic, formulas, pricing, commission structures** — especially in domain-specific fields.
- **Database schemas and sample data** — even structural leaks can be material.
- **Credentials, API keys, tokens, connection strings, certificates.**
- **Internal-only documents** — architecture diagrams, RFCs, client meeting notes.
- **Third-party data the client has rights to** — partner data, purchased datasets.

Safe framing: if you didn't create it, and it came from the client's systems, treat it as theirs.

---

## The hard rules

For any work on a client engagement, unless explicitly overridden by a written contract or an approved tool configuration, the rules are:

1. **No customer data in prompts.** Ever. Not for debugging, not "just this once," not even anonymized by hand.
2. **No credentials, keys, or tokens in prompts.** Not even commented-out.
3. **No client source code into a public AI tool** (free ChatGPT, non-enterprise Claude.ai, consumer Gemini, etc.).
4. **Approved tools only.** Use the company's approved AI tool configuration — Copilot Enterprise, Claude via an approved endpoint, Cursor with Business settings, or whatever your org has sanctioned for the engagement.
5. **Approved models only.** Some clients forbid specific providers contractually. Respect the routing list.
6. **No screenshots of client data into multimodal chat.** Same rule, different channel.

These aren't moral rules — they're contractual and often regulatory. A single breach can end a client relationship.

---

## Why tool choice matters

Not all AI surfaces are equal from a data-handling perspective:

- **Enterprise / Business tiers** (Copilot Enterprise, Cursor Business, Anthropic API via your org's account) typically offer: data-not-used-for-training, regional processing, SSO, audit logs.
- **Consumer tiers** (free ChatGPT, Claude.ai free/Pro, Copilot Individual) often train on prompts by default and store data differently.
- **On-device / self-hosted** options exist (Ollama, local models) but lag frontier capability — useful for highly regulated workloads, less so for daily productivity.

The approved tool is approved because someone reviewed the contract terms. Don't second-guess it mid-task. If you think the approved tool is wrong for a specific job, escalate — don't reroute through a consumer tool.

---

## Redaction is not a workaround

A common anti-pattern: *"I'll just replace the customer name and run it through ChatGPT."*

This does not work:

- Structural signals (schema, column names, ID formats) often identify the client even without names.
- You will miss fields — timestamps, geos, internal IDs, comments embedded in code.
- The tool's logs still contain the redacted-but-leaky data.
- Your redaction discipline degrades at 5 PM on a Friday.

The rule is simpler than "redact carefully": if the data came from the client, it stays in the approved tool.

---

## What the session will ask you to try

Session 1's hands-on exercise uses sandbox code — a non-client repo specifically provided for the course. That lets you experiment freely across tools and models without worrying about IP boundaries. In real client work, the same exercise would be run only in the approved tool for that engagement.

The habit the session builds: **check the tool before the prompt.** Before you paste, look at the URL bar, the login badge, the tool config. If it is the consumer tier, the client's code does not go there.

---

## Key Takeaways

- Client IP is broader than source code: customer data, credentials, schemas, business logic, and internal docs all qualify. Default to "everything from the client is theirs."
- Approved tools only. Consumer-tier AI surfaces are not an option for client work, even for "quick" tasks.
- Redaction is not a safe workaround. The rule is "approved tool" — not "scrubbed prompt."

---

## External References

- **Anthropic — Privacy policy and data use** — what Anthropic does with API and Claude.ai inputs · https://www.anthropic.com/legal/privacy
- **GitHub Copilot — About Copilot Individual / Business data handling** — differences in data retention and training behavior · https://docs.github.com/en/copilot/overview-of-github-copilot/about-github-copilot-individual `[verify URL — search "Copilot data handling"]`
- **Cursor — Privacy Mode** — how Cursor handles code when Privacy Mode is enabled · https://docs.cursor.com/settings/privacy `[verify URL]`
- **OWASP — Top 10 for LLM Applications** — LLM01 Prompt Injection and LLM06 Sensitive Information Disclosure are directly relevant · https://owasp.org/www-project-top-10-for-large-language-model-applications/

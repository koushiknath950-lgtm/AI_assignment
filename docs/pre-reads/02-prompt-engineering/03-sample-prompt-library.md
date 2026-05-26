# Sample Prompt Library: Starter Templates for .NET, Angular, Node.js, React
<!-- session: 02-prompt-engineering · estimated read: ~10 min -->

**What this covers:** Four reusable prompt templates — one per common stack — shown in R/T/C/E form. Use these as starting points for your own library.

---

## How to use this library

These are templates, not finished prompts. Each has placeholders (`{SYMBOL}`, `{FILE}`, `{CONSTRAINT}`) you fill in per task. The value is the *structure*, not the exact wording.

A useful workflow:

1. Pick the template that matches your task.
2. Fill the placeholders.
3. Paste code or reference files.
4. Run. If the output is wrong, refine one of the four parts — don't rewrite from scratch.
5. When a filled-in version consistently works, save it to your team prompt library as a new named prompt.

The session's homework has you seed a `prompts/` folder in your team repo. Think of this file as the first entry in that folder.

---

## Template 1 — .NET (controller or service generation)

A common daily task: generate a new controller endpoint or service class from a spec or a model. The pattern:

```
<role>
You are a senior .NET 8 backend engineer. You write idiomatic ASP.NET Core
code and follow repository conventions over framework defaults.
</role>

<task>
Add a new endpoint `{HTTP_METHOD} {ROUTE}` to `{CONTROLLER_FILE}` that
{BEHAVIOR_DESCRIPTION}. The endpoint must {KEY_REQUIREMENT}.
</task>

<code>
{PASTE THE CONTROLLER + ANY REFERENCED INTERFACES + THE DTO}
</code>

<constraints>
- Match the existing controller's injection pattern (constructor injection).
- Use `ILogger<T>` for logging; match the existing log-message format.
- Return `ActionResult<T>` with appropriate status codes (200, 400, 404).
- Validate inputs with data annotations on the request DTO.
- Do not introduce new NuGet packages.
- If unsure about a method signature, say so — do not invent symbols.
</constraints>

<output_format>
Return a unified diff against the pasted files. Include any new DTOs or
validator classes as new files in the diff. No prose preamble.
</output_format>
```

Why this works: constraints pin the stack (.NET 8), prevent dependency drift, and reference *existing* conventions rather than generic best practices. Expected-output forces a reviewable diff instead of a code-fenced explanation.

---

## Template 2 — Angular (component + service)

Angular feature work usually means a component, a service, a module entry, and sometimes a route. The pattern handles all of them in one pass:

```
<role>
You are a senior Angular engineer writing idiomatic Angular 17+ standalone
components with signals where appropriate.
</role>

<task>
Add a new feature `{FEATURE_NAME}`: a standalone component at
`{COMPONENT_PATH}` and a supporting service at `{SERVICE_PATH}`. The
component {COMPONENT_BEHAVIOR}. The service {SERVICE_BEHAVIOR}.
</task>

<code>
{PASTE RELATED COMPONENTS, THE NEAREST ROUTING CONFIG, AND THE MODULE
IT PLUGS INTO}
</code>

<constraints>
- Use standalone components (no `@NgModule` decoration on the new component).
- Use `inject()` in the service for DI, not constructor injection.
- Use signals for reactive local state; use `toSignal()` for observable input.
- Use `HttpClient` — do not introduce other HTTP libraries.
- Style: use the existing SCSS variables in `src/styles/_tokens.scss`.
- Unit tests in `*.spec.ts` with Jest (existing config).
</constraints>

<output_format>
Return the new files inline, each preceded by its full path as an H3 heading.
Then return a diff against the routing config to wire the route.
</output_format>
```

Why this works: the task sentence names the two artifacts explicitly, so the model doesn't decide scope on its own. The constraint on signals vs observables is a stack-version decision the model won't guess correctly without the hint.

---

## Template 3 — Node.js (Express or Fastify handler)

Backend Node.js work often means adding a route, a validator, and a handler. The pattern:

```
<role>
You are a senior Node.js backend engineer using {FRAMEWORK} on Node 20+.
You write defensive, testable handlers.
</role>

<task>
Add a new route `{HTTP_METHOD} {ROUTE}` in `{ROUTER_FILE}` that
{BEHAVIOR}. Include request validation and structured error responses.
</task>

<code>
{PASTE ROUTER FILE, EXISTING SIMILAR ROUTE, AND THE RELEVANT SERVICE}
</code>

<constraints>
- Validate request body/params with `zod` (already in the project).
- Return JSON errors using the existing `AppError` class — match its shape.
- Structured logging via `pino` (already set up); log on request start and
  on error, not on happy-path return.
- No new dependencies. Use `async/await`, not `.then()` chains.
- Keep the handler pure — no direct DB calls inside; delegate to the
  existing service layer.
</constraints>

<output_format>
Return a unified diff. If a new validator or DTO is needed, include it as
a new file in the diff. End with a one-line summary of what you added.
</output_format>
```

Why this works: the constraint on validation (zod) and logging (pino) is the kind of detail the model will invent if you don't state it — and getting that invention wrong means a refactor round later.

---

## Template 4 — React (hook + component)

React feature work often factors into a custom hook plus a component that uses it. The pattern:

```
<role>
You are a senior React engineer using React 18+ with hooks and
TypeScript strict mode. You write accessible components and keep
state local unless it needs to be shared.
</role>

<task>
Create a custom hook `{HOOK_NAME}` in `{HOOK_PATH}` that {HOOK_BEHAVIOR}.
Create a component `{COMPONENT_NAME}` in `{COMPONENT_PATH}` that uses
the hook and {UI_BEHAVIOR}.
</task>

<code>
{PASTE A SIMILAR EXISTING HOOK + COMPONENT, THE NEAREST TYPES FILE,
AND THE ENTRY POINT THAT WILL RENDER THE NEW COMPONENT}
</code>

<constraints>
- TypeScript strict — no `any`, no non-null assertions without comment.
- Styling: TailwindCSS classes (already configured). Do not add a CSS file.
- Accessibility: semantic HTML, correct ARIA where needed, keyboard support.
- Testing: include a `*.test.tsx` file using React Testing Library
  (existing setup).
- State: `useState`/`useReducer` locally; do not reach for a global store.
- Data fetching: use the existing `useApi` wrapper — do not call `fetch`
  directly.
</constraints>

<output_format>
Return each new file inline with its full path as an H3 heading. No diff
for new files is needed. End with a one-sentence note on any assumption
made about the `useApi` wrapper's return shape.
</output_format>
```

Why this works: the ask for the *nearest types file* pulls in type-shape context the model needs to avoid `any`. Constraints on styling and fetching pin the stack. The "note on assumption" clause is a cheap way to surface invented behavior before you merge.

---

## How to evolve these into your team library

The templates above are generic. Your library should be specific. After Session 2:

- Save the filled-in version that worked, not the empty template.
- Name it for the task: `prompts/generate-dotnet-controller.md`, not `prompts/template-1.md`.
- Commit it. Review it in PRs the same way you review code.
- When your conventions change — new test library, new logging format — update the prompt. The prompt is code.

Over six months a team typically accumulates 15–30 named prompts. That's the library.

---

## Key Takeaways

- Templates are structure with holes. Every template you'll reuse hits the same four parts (R/T/C/E) regardless of stack.
- Constraints that reference your *existing* conventions (libraries, logging format, style tokens) prevent most "looks right but doesn't match" failures.
- Save the filled-in version, not the empty template. Your team library is a set of committed prompts, not a wiki of patterns.

---

## External References

> These links are supplementary — not required reading before the session.

- **Anthropic — Prompt library** — curated example prompts across many use cases · https://docs.anthropic.com/en/prompt-library/library
- **Anthropic Cookbook** — runnable notebooks demonstrating prompt techniques · https://github.com/anthropics/anthropic-cookbook
- **Cursor — Rules for AI** — how to attach reusable prompt guidance to a project · https://docs.cursor.com/context/rules-for-ai `[verify URL]`
- **GitHub — Awesome ChatGPT Prompts** — community prompt collection (skim for shape, not quality) · https://github.com/f/awesome-chatgpt-prompts

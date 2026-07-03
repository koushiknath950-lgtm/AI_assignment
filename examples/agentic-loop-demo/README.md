# Agentic Loop Lifecycle Demo

Two runnable implementations of the same four-step loop:

1. **Send** the conversation history (system prompt, prior messages, prior tool results) to Claude via the Messages API.
2. **Inspect `stop_reason`**: `"tool_use"` means Claude wants to call a tool and the loop continues; `"end_turn"` means it's done.
3. **If `tool_use`**: run the requested tool(s) locally, append the tool call and its result to history, go back to step 1.
4. **If `end_turn`**: present the final response.

The critical detail is step 3 — tool results are appended to history as a new message so Claude can see them on the next call. Skip that and the model has no idea the tool ever ran.

## `console/` — the loop, bare

A single-file .NET console app (`Program.cs`) that talks to `https://api.anthropic.com/v1/messages` directly with `HttpClient` — no Anthropic SDK — so the raw request/response shape is visible. It prints each step as it happens:

```
[Step 1] Sending request (iteration 1)...
[Step 2] stop_reason = "tool_use"
[Step 3] Executing tool 'calculator' with input {"operation":"multiply","a":42,"b":17}
[Step 3] -> result: 714
[Step 1] Sending request (iteration 2)...
[Step 2] stop_reason = "end_turn"
[Step 4] Claude finished. Final answer:
...
```

Run it:

```powershell
$env:ANTHROPIC_API_KEY = "sk-ant-..."
cd console
dotnet run
```

It has two tools: `calculator` (add/subtract/multiply/divide) and `get_weather` (mock data for a handful of cities). Try: *"What is 42 * 17, then add 8? Also what's the weather in Tokyo?"*

## `backend/` + `frontend/` — the same loop behind a chat UI

Same lifecycle, split so the Angular app never sees the API key:

- **`backend/`** (.NET minimal API) — `POST /api/chat` runs the exact loop above server-side and returns `{ messages, steps, finalText }`. `messages` is the opaque running history; the client hands it back on the next call so the server stays stateless. `steps` is the per-iteration trace (`stopReason`, any `toolCalls`) so the UI can render what happened, not just the final answer.
- **`frontend/`** (Angular 18, standalone components) — a minimal chat UI (`chat.service.ts` + `app.component.ts`) that posts each message and renders every loop iteration underneath it.

Run both (two terminals):

```powershell
$env:ANTHROPIC_API_KEY = "sk-ant-..."
cd backend
dotnet run
```

```powershell
cd frontend
npm start   # ng serve, http://localhost:4200
```

The frontend is hardcoded to call the backend at `http://localhost:5264` (see `chat.service.ts`); CORS is opened for `http://localhost:4200` in `backend/Program.cs`.

## Why a backend proxy at all?

Anthropic's API can technically be called straight from a browser for quick prototyping, but that means the API key ships in your JS bundle and is visible in every network request. The backend here holds the key, runs the loop, and only ever sends Angular the conversation content and a trace of what happened — the same shape you'd use in a real app.

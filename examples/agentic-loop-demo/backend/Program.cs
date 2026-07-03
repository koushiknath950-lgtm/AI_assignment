// Backend proxy that runs the Claude agentic loop lifecycle server-side.
// The Angular frontend never talks to Anthropic directly and never sees the API key --
// it just POSTs a message and gets back the full step-by-step trace plus the final answer.
//
// Run:
//   $env:ANTHROPIC_API_KEY = "sk-ant-..."
//   dotnet run

using System.Text;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddHttpClient("anthropic", client =>
{
    client.BaseAddress = new Uri("https://api.anthropic.com/");
    client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
});

var app = builder.Build();
app.UseCors();

var apiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
var model = Environment.GetEnvironmentVariable("ANTHROPIC_MODEL") ?? "claude-sonnet-5";
const string systemPrompt = "You are a concise assistant. Use tools when they help answer accurately.";
var tools = BuildToolDefinitions();

app.MapPost("/api/chat", async (ChatRequest request, IHttpClientFactory httpClientFactory) =>
{
    if (string.IsNullOrWhiteSpace(apiKey))
    {
        return Results.Problem("ANTHROPIC_API_KEY is not set on the server.", statusCode: 500);
    }

    // The client hands back whatever "messages" array we returned last turn,
    // so multi-turn history round-trips through the frontend without the
    // backend needing session state.
    var messages = request.Messages is { } existing
        ? JsonNode.Parse(existing.ToJsonString())!.AsArray()
        : new JsonArray();

    messages.Add(new JsonObject { ["role"] = "user", ["content"] = request.UserMessage });

    var http = httpClientFactory.CreateClient("anthropic");
    if (!http.DefaultRequestHeaders.Contains("x-api-key"))
    {
        http.DefaultRequestHeaders.Add("x-api-key", apiKey);
    }

    var steps = new List<StepDto>();
    const int maxIterations = 8; // safety guard against runaway loops

    for (var iteration = 1; iteration <= maxIterations; iteration++)
    {
        // STEP 1: send the full conversation history to Claude.
        var requestBody = new JsonObject
        {
            ["model"] = model,
            ["max_tokens"] = 1024,
            ["system"] = systemPrompt,
            ["tools"] = tools.DeepClone(),
            ["messages"] = messages.DeepClone()
        };

        using var response = await http.PostAsync("v1/messages",
            new StringContent(requestBody.ToJsonString(), Encoding.UTF8, "application/json"));

        var responseText = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            return Results.Problem($"Anthropic API error {(int)response.StatusCode}: {responseText}", statusCode: 502);
        }

        var responseJson = JsonNode.Parse(responseText)!;
        var content = responseJson["content"]!.AsArray();

        // STEP 2: inspect stop_reason -- this decides what happens next.
        var stopReason = responseJson["stop_reason"]!.GetValue<string>();

        if (stopReason == "tool_use")
        {
            // STEP 3: execute every requested tool locally, then feed results back in.
            messages.Add(new JsonObject { ["role"] = "assistant", ["content"] = content.DeepClone() });

            var toolCalls = new List<ToolCallDto>();
            var toolResults = new JsonArray();

            foreach (var block in content)
            {
                if (block!["type"]!.GetValue<string>() != "tool_use") continue;

                var toolUseId = block["id"]!.GetValue<string>();
                var toolName = block["name"]!.GetValue<string>();
                var toolInput = block["input"]!;
                var result = ExecuteTool(toolName, toolInput);

                toolCalls.Add(new ToolCallDto(toolName, toolInput.ToJsonString(), result));
                toolResults.Add(new JsonObject
                {
                    ["type"] = "tool_result",
                    ["tool_use_id"] = toolUseId,
                    ["content"] = result
                });
            }

            // Tool results go back as a user message -- this is what lets Claude
            // reason about the new information on the next iteration.
            messages.Add(new JsonObject { ["role"] = "user", ["content"] = toolResults });

            steps.Add(new StepDto(iteration, stopReason, toolCalls, null));
            continue; // back to Step 1 with the updated history
        }

        // STEP 4: end_turn (or any other terminal stop_reason) -- present the final answer.
        var finalText = string.Concat(content
            .Where(b => b!["type"]!.GetValue<string>() == "text")
            .Select(b => b!["text"]!.GetValue<string>()));

        messages.Add(new JsonObject { ["role"] = "assistant", ["content"] = content.DeepClone() });
        steps.Add(new StepDto(iteration, stopReason, new List<ToolCallDto>(), finalText));

        return Results.Ok(new ChatResponse(messages, steps, finalText));
    }

    return Results.Problem("Stopped after max iterations without an end_turn (safety guard).", statusCode: 500);
});

app.Run();

// --- Tool definitions sent to Claude, and their local implementations ---------------

static JsonArray BuildToolDefinitions() => new()
{
    new JsonObject
    {
        ["name"] = "calculator",
        ["description"] = "Evaluate a basic arithmetic operation on two numbers.",
        ["input_schema"] = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["operation"] = new JsonObject
                {
                    ["type"] = "string",
                    ["enum"] = new JsonArray { "add", "subtract", "multiply", "divide" }
                },
                ["a"] = new JsonObject { ["type"] = "number" },
                ["b"] = new JsonObject { ["type"] = "number" }
            },
            ["required"] = new JsonArray { "operation", "a", "b" }
        }
    },
    new JsonObject
    {
        ["name"] = "get_weather",
        ["description"] = "Get the current weather for a city (mock data, for demo purposes).",
        ["input_schema"] = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject { ["city"] = new JsonObject { ["type"] = "string" } },
            ["required"] = new JsonArray { "city" }
        }
    }
};

static string ExecuteTool(string name, JsonNode input) => name switch
{
    "calculator" => RunCalculator(input),
    "get_weather" => RunGetWeather(input),
    _ => throw new InvalidOperationException($"Unknown tool: {name}")
};

static string RunCalculator(JsonNode input)
{
    var op = input!["operation"]!.GetValue<string>();
    var a = input["a"]!.GetValue<double>();
    var b = input["b"]!.GetValue<double>();

    double result = op switch
    {
        "add" => a + b,
        "subtract" => a - b,
        "multiply" => a * b,
        "divide" => b != 0 ? a / b : double.NaN,
        _ => double.NaN
    };

    return result.ToString();
}

static string RunGetWeather(JsonNode input)
{
    var city = input!["city"]!.GetValue<string>();
    var mockData = new Dictionary<string, string>
    {
        ["paris"] = "14°C, overcast",
        ["tokyo"] = "27°C, humid",
        ["mumbai"] = "31°C, thunderstorms",
        ["london"] = "12°C, light rain"
    };

    return mockData.TryGetValue(city.Trim().ToLowerInvariant(), out var report)
        ? $"{city}: {report}"
        : $"{city}: no data available";
}

// --- Request/response contracts shared with the Angular frontend --------------------

record ChatRequest(JsonArray? Messages, string UserMessage);
record ToolCallDto(string Name, string Input, string Result);
record StepDto(int Iteration, string StopReason, List<ToolCallDto> ToolCalls, string? FinalText);
record ChatResponse(JsonArray Messages, List<StepDto> Steps, string FinalText);

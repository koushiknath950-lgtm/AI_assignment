// OpenAI agentic loop using the same four-step lifecycle.
// Same loop structure as Claude version; only the wire format differs.
// No OpenAI SDK is used on purpose: raw HttpClient + JsonNode calls make the
// actual API shapes (finish_reason, tool_calls, role: "tool") visible.
//
// Run:
//   $env:OPENAI_API_KEY = "sk-proj-..."
//   dotnet run
//
// Try asking things like:
//   "What is 42 * 17, then add 8?"
//   "What's the weather in Paris and in Tokyo? Which is warmer?"

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Set OPENAI_API_KEY before running this demo.");
    return;
}

var model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-4o";

using var http = new HttpClient { BaseAddress = new Uri("https://api.openai.com/") };
http.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

// --- Tool definitions for OpenAI -------------------------------------------------------

var tools = new JsonArray
{
    new JsonObject
    {
        ["type"] = "function",
        ["function"] = new JsonObject
        {
            ["name"] = "calculator",
            ["description"] = "Evaluate a basic arithmetic operation on two numbers.",
            ["parameters"] = new JsonObject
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
        }
    },
    new JsonObject
    {
        ["type"] = "function",
        ["function"] = new JsonObject
        {
            ["name"] = "get_weather",
            ["description"] = "Get the current weather for a city (mock data, for demo purposes).",
            ["parameters"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = new JsonObject
                {
                    ["city"] = new JsonObject { ["type"] = "string" }
                },
                ["required"] = new JsonArray { "city" }
            }
        }
    }
};

// --- Local tool implementations (this is YOUR code, Claude never runs it directly) ---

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

static string ExecuteTool(string name, JsonNode input) => name switch
{
    "calculator" => RunCalculator(input),
    "get_weather" => RunGetWeather(input),
    _ => throw new InvalidOperationException($"Unknown tool: {name}")
};

// --- Conversation state ---------------------------------------------------------------

const string systemPrompt = "You are a concise assistant. Use tools when they help answer accurately.";
var messages = new JsonArray();

Console.Write("You: ");
var userInput = Console.ReadLine() ?? "What is 42 * 17, then add 8? Also, what's the weather in Tokyo?";
messages.Add(new JsonObject
{
    ["role"] = "user",
    ["content"] = userInput
});

// --- The agentic loop (same four steps, different wire format) ---

const int maxIterations = 8;
for (var iteration = 1; iteration <= maxIterations; iteration++)
{
    // STEP 1: send the full conversation history to OpenAI.
    Console.WriteLine($"\n[Step 1] Sending request (iteration {iteration})...");

    var requestBody = new JsonObject
    {
        ["model"] = model,
        ["max_tokens"] = 1024,
        ["system"] = systemPrompt,
        ["tools"] = tools.DeepClone(),
        ["messages"] = messages.DeepClone()
    };

    using var response = await http.PostAsync(
        "v1/chat/completions",
        new StringContent(requestBody.ToJsonString(), Encoding.UTF8, "application/json"));

    var responseText = await response.Content.ReadAsStringAsync();
    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"API error {(int)response.StatusCode}: {responseText}");
        return;
    }

    var responseJson = JsonNode.Parse(responseText)!;
    var choice = responseJson["choices"]![0]!;
    var assistantMessage = choice["message"]!;

    // STEP 2: inspect finish_reason. "tool_calls" = loop continues; "stop" = done.
    var finishReason = choice["finish_reason"]!.GetValue<string>();
    Console.WriteLine($"[Step 2] finish_reason = \"{finishReason}\"");

    if (finishReason == "tool_calls")
    {
        // STEP 3: execute every requested tool locally, then feed the results back in.

        // First, add the assistant's message (which includes its tool_calls array) to history.
        messages.Add(new JsonObject
        {
            ["role"] = "assistant",
            ["content"] = assistantMessage["content"]!,
            ["tool_calls"] = assistantMessage["tool_calls"]!.DeepClone()
        });

        // Now execute each tool and add the results separately.
        var toolCalls = assistantMessage["tool_calls"]!.AsArray();
        foreach (var toolCall in toolCalls)
        {
            var toolId = toolCall!["id"]!.GetValue<string>();
            var toolName = toolCall["function"]!["name"]!.GetValue<string>();
            var toolInput = JsonNode.Parse(toolCall["function"]!["arguments"]!.GetValue<string>())!;

            Console.WriteLine($"[Step 3] Executing tool '{toolName}' with input {toolInput.ToJsonString()}");
            var result = ExecuteTool(toolName, toolInput);
            Console.WriteLine($"[Step 3] -> result: {result}");

            // In OpenAI's format, tool results go back as separate messages with role "tool".
            messages.Add(new JsonObject
            {
                ["role"] = "tool",
                ["tool_call_id"] = toolId,
                ["content"] = result
            });
        }

        continue; // back to Step 1 with the updated history
    }

    // STEP 4: finish_reason is "stop" (or other terminal reason) -- present the final answer.
    Console.WriteLine("[Step 4] OpenAI finished. Final answer:\n");
    if (assistantMessage["content"] is { } content)
    {
        Console.WriteLine(content.GetValue<string>());
    }
    return;
}

Console.WriteLine($"Stopped after {maxIterations} iterations without finish_reason=\"stop\" (safety guard).");

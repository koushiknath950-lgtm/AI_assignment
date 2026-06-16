using System.Text.Json;
using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Application.Services;
using DatabaseAssistant.Application.Tools;
using DatabaseAssistant.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DatabaseAssistant.Application.Agents;

public class AnthropicSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "claude-haiku-4-5-20251001";
}

public class AgentService
{
    private readonly ToolRegistry _registry;
    private readonly ConversationService _conversations;
    private readonly ILogger<AgentService> _logger;
    private readonly IClaudeClient _claude;

    public AgentService(
        ToolRegistry registry,
        ConversationService conversations,
        ILogger<AgentService> logger,
        IClaudeClient claude)
    {
        _registry = registry;
        _conversations = conversations;
        _logger = logger;
        _claude = claude;
    }

    public async Task<ChatResponse> ProcessAsync(
        ChatRequest request,
        string userId,
        IEnumerable<string> userRoles,
        CancellationToken ct = default)
    {
        var rolesList = userRoles.ToList();
        var conversation = await _conversations.GetOrCreateAsync(request.ConversationId, userId, ct);
        await _conversations.AppendUserMessageAsync(conversation.Id, request.Message, ct);

        var history = await _conversations.LoadHistoryAsync(conversation.Id, ct);
        var messages = history
            .Select(m => (object)new
            {
                role = m.Role == MessageRole.User ? "user" : "assistant",
                content = TryExtractText(m.Content)
            })
            .ToList();

        var tools = _registry.All
            .Select(t => new { name = t.Name, description = t.Description, input_schema = t.InputSchema })
            .ToList<object>();

        var toolCallSummaries = new List<ToolCallSummary>();
        string finalAnswer = string.Empty;
        int maxIterations = 10;

        while (maxIterations-- > 0)
        {
            var responseElement = await _claude.SendAsync(messages, tools, ct);
            var stopReason = responseElement.TryGetProperty("stop_reason", out var sr) ? sr.GetString() : null;
            var content = responseElement.TryGetProperty("content", out var c) ? c : default;

            if (stopReason == "end_turn")
            {
                if (content.ValueKind == JsonValueKind.Array)
                    foreach (var block in content.EnumerateArray())
                        if (block.TryGetProperty("type", out var bt) && bt.GetString() == "text")
                            if (block.TryGetProperty("text", out var txt))
                                finalAnswer = txt.GetString() ?? string.Empty;
                break;
            }

            if (stopReason == "tool_use" && content.ValueKind == JsonValueKind.Array)
            {
                // Add assistant turn verbatim
                var rawContent = JsonSerializer.Deserialize<JsonElement>(content.GetRawText());
                messages.Add((object)new { role = "assistant", content = rawContent });

                // Dispatch each tool_use block and collect results
                var toolResults = new List<object>();
                foreach (var block in content.EnumerateArray())
                {
                    if (!block.TryGetProperty("type", out var typeEl) || typeEl.GetString() != "tool_use")
                        continue;

                    var toolId = block.TryGetProperty("id", out var idEl) ? idEl.GetString() ?? string.Empty : string.Empty;
                    var toolName = block.TryGetProperty("name", out var tnEl) ? tnEl.GetString() ?? string.Empty : string.Empty;
                    var toolInput = block.TryGetProperty("input", out var inpEl) ? inpEl : default;

                    var tool = _registry.Get(toolName);
                    string resultJson;
                    if (tool == null)
                    {
                        resultJson = """{"error":"UNKNOWN_TOOL"}""";
                    }
                    else
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        var result = await tool.ExecuteAsync(toolInput, userId, rolesList, ct);
                        sw.Stop();
                        _logger.LogInformation("Tool {Tool} executed in {Ms}ms for user {UserId}",
                            tool.Name, sw.ElapsedMilliseconds, userId);
                        resultJson = result.GetRawText();
                        toolCallSummaries.Add(new ToolCallSummary(tool.Name, SummariseInput(toolInput)));
                    }

                    toolResults.Add(new { type = "tool_result", tool_use_id = toolId, content = resultJson });
                }

                messages.Add((object)new { role = "user", content = toolResults });
            }
            else
            {
                // Unexpected stop — extract any text and exit loop
                if (content.ValueKind == JsonValueKind.Array)
                    foreach (var block in content.EnumerateArray())
                        if (block.TryGetProperty("type", out var bt) && bt.GetString() == "text")
                            if (block.TryGetProperty("text", out var txt))
                                finalAnswer = txt.GetString() ?? string.Empty;
                break;
            }
        }

        finalAnswer = SanitiseAnswer(finalAnswer);
        await _conversations.AppendAssistantMessageAsync(conversation.Id, finalAnswer, ct);
        return new ChatResponse(conversation.Id, finalAnswer, toolCallSummaries, []);
    }

    private static string TryExtractText(string contentJson)
    {
        try
        {
            var blocks = JsonSerializer.Deserialize<JsonElement[]>(contentJson);
            var b = blocks?.FirstOrDefault(x =>
                x.TryGetProperty("type", out var t) && t.GetString() == "text");
            return b?.TryGetProperty("text", out var txt) == true
                ? txt.GetString() ?? contentJson : contentJson;
        }
        catch { return contentJson; }
    }

    private static string SummariseInput(JsonElement input)
    {
        try
        {
            if (input.ValueKind != JsonValueKind.Object) return string.Empty;
            return string.Join(", ", input.EnumerateObject()
                .Where(p => p.Value.ValueKind != JsonValueKind.Null)
                .Select(p => $"{p.Name}={p.Value}"));
        }
        catch { return string.Empty; }
    }

    private static readonly string[] _leakPatterns =
        ["dbo.", "chat.", "SELECT ", "FROM ", "WHERE ", "INSERT ", "UPDATE ", "DELETE "];

    private static string SanitiseAnswer(string answer) =>
        _leakPatterns.Any(p => answer.Contains(p, StringComparison.OrdinalIgnoreCase))
            ? "I encountered an issue processing your request. Please rephrase your question."
            : answer;
}

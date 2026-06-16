using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace DatabaseAssistant.Application.Agents;

/// <summary>
/// Keyword-based stand-in for the real Claude client. Used when no Anthropic API key is configured.
/// Selects a DB tool from the user's message, executes it (real DB query), then summarises the results.
/// </summary>
public class MockClaudeClient : IClaudeClient
{
    private readonly ILogger<MockClaudeClient> _logger;

    // Countries mentioned in natural language that map to DB country values
    private static readonly Dictionary<string, string> CountryAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["usa"] = "USA", ["us"] = "USA", ["united states"] = "USA", ["america"] = "USA",
        ["uk"] = "UK", ["united kingdom"] = "UK", ["britain"] = "UK",
        ["germany"] = "Germany", ["german"] = "Germany",
        ["france"] = "France", ["french"] = "France",
        ["india"] = "India", ["indian"] = "India",
        ["australia"] = "Australia", ["australian"] = "Australia",
        ["canada"] = "Canada", ["canadian"] = "Canada",
        ["japan"] = "Japan", ["japanese"] = "Japan",
        ["china"] = "China", ["chinese"] = "China",
    };

    private static readonly string[] CustomerStatuses = ["Active", "Inactive", "Suspended"];
    private static readonly string[] OrderStatuses = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];

    public MockClaudeClient(ILogger<MockClaudeClient> logger) => _logger = logger;

    public Task<JsonElement> SendAsync(List<object> messages, List<object> tools, CancellationToken ct)
    {
        var messagesJson = JsonSerializer.Serialize(messages);
        var messagesEl = JsonDocument.Parse(messagesJson).RootElement;

        var response = IsSummarizeTurn(messagesEl)
            ? BuildSummarizeResponse(messagesEl)
            : BuildToolUseResponse(GetLastUserText(messagesEl));

        _logger.LogInformation("[MockClaudeClient] Returning stop_reason={StopReason}",
            response.GetProperty("stop_reason").GetString());

        return Task.FromResult(response);
    }

    // --- Turn detection ---

    private static bool IsSummarizeTurn(JsonElement messages)
    {
        foreach (var msg in messages.EnumerateArray().Reverse())
        {
            if (!TryGetRole(msg, out var role) || role != "user") continue;

            if (msg.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
                foreach (var item in content.EnumerateArray())
                    if (item.TryGetProperty("type", out var t) && t.GetString() == "tool_result")
                        return true;
            break;
        }
        return false;
    }

    private static string GetLastUserText(JsonElement messages)
    {
        foreach (var msg in messages.EnumerateArray().Reverse())
        {
            if (!TryGetRole(msg, out var role) || role != "user") continue;
            if (!msg.TryGetProperty("content", out var content)) continue;

            if (content.ValueKind == JsonValueKind.String)
                return content.GetString() ?? string.Empty;

            // String text block inside array content
            if (content.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in content.EnumerateArray())
                {
                    // Skip tool_result blocks
                    if (item.TryGetProperty("type", out var t) && t.GetString() == "tool_result")
                        continue;
                    if (t.GetString() == "text" && item.TryGetProperty("text", out var txt))
                        return txt.GetString() ?? string.Empty;
                }
            }
        }
        return string.Empty;
    }

    // --- Tool-use turn ---

    private JsonElement BuildToolUseResponse(string userText)
    {
        var lower = userText.ToLowerInvariant();
        var toolName = SelectTool(lower);
        var input = BuildInput(toolName, lower);
        var toolId = $"mock_{Guid.NewGuid():N}"[..13];

        var response = new
        {
            stop_reason = "tool_use",
            content = new[]
            {
                new
                {
                    type = "tool_use",
                    id = toolId,
                    name = toolName,
                    input
                }
            }
        };

        return JsonDocument.Parse(JsonSerializer.Serialize(response)).RootElement;
    }

    private static string SelectTool(string lower)
    {
        bool isCount = lower.Contains("how many") || lower.Contains("count") || lower.Contains("total number");
        bool isOrder = lower.Contains("order");
        bool isCustomer = lower.Contains("customer") || lower.Contains("client");

        if (isCount && isOrder) return "order_count";
        if (isCount) return "customer_count";
        if (isOrder) return "order_search";
        return "customer_search";
    }

    private static object BuildInput(string toolName, string lower)
    {
        var country = ExtractCountry(lower);
        var custStatus = ExtractStatus(lower, CustomerStatuses);
        var ordStatus = ExtractStatus(lower, OrderStatuses);
        bool? premium = lower.Contains("premium") ? true : null;

        return toolName switch
        {
            "customer_count" => BuildAnon(country, custStatus, premium, null, null),
            "order_count"    => BuildAnon(null, ordStatus, null, null, null),
            "order_search"   => BuildAnon(null, ordStatus, null, 1, 20),
            _                => BuildAnon(country, custStatus, premium, 1, 20),  // customer_search
        };
    }

    // Builds an anonymous object omitting null fields
    private static object BuildAnon(string? country, string? status, bool? premium, int? page, int? pageSize)
    {
        var dict = new Dictionary<string, object>();
        if (country != null) dict["country"] = country;
        if (status != null) dict["status"] = status;
        if (premium == true) dict["premium_only"] = true;
        if (page.HasValue) dict["page"] = page.Value;
        if (pageSize.HasValue) dict["page_size"] = pageSize.Value;
        return dict;
    }

    private static string? ExtractCountry(string lower)
    {
        foreach (var (alias, canonical) in CountryAliases)
            if (lower.Contains(alias))
                return canonical;
        return null;
    }

    private static string? ExtractStatus(string lower, string[] statuses)
    {
        foreach (var s in statuses)
            if (lower.Contains(s.ToLowerInvariant()))
                return s;
        return null;
    }

    // --- Summarize turn ---

    private static JsonElement BuildSummarizeResponse(JsonElement messages)
    {
        var (toolName, resultJson) = ExtractToolResult(messages);
        var answer = GenerateSummary(toolName, resultJson);

        var response = new
        {
            stop_reason = "end_turn",
            content = new[] { new { type = "text", text = answer } }
        };

        return JsonDocument.Parse(JsonSerializer.Serialize(response)).RootElement;
    }

    private static (string toolName, string resultJson) ExtractToolResult(JsonElement messages)
    {
        string toolName = "customer_search";
        string resultJson = "{}";

        // Find tool name from assistant message (the one before the tool_result user message)
        foreach (var msg in messages.EnumerateArray().Reverse())
        {
            if (!TryGetRole(msg, out var role)) continue;

            if (role == "user" && msg.TryGetProperty("content", out var uc) && uc.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in uc.EnumerateArray())
                {
                    if (item.TryGetProperty("type", out var t) && t.GetString() == "tool_result"
                        && item.TryGetProperty("content", out var c))
                    {
                        resultJson = c.ValueKind == JsonValueKind.String
                            ? c.GetString() ?? "{}"
                            : c.GetRawText();
                    }
                }
            }

            if (role == "assistant" && msg.TryGetProperty("content", out var ac) && ac.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in ac.EnumerateArray())
                {
                    if (item.TryGetProperty("type", out var t) && t.GetString() == "tool_use"
                        && item.TryGetProperty("name", out var n))
                    {
                        toolName = n.GetString() ?? toolName;
                        break;
                    }
                }
                break;
            }
        }

        return (toolName, resultJson);
    }

    private static string GenerateSummary(string toolName, string resultJson)
    {
        try
        {
            var result = JsonDocument.Parse(resultJson).RootElement;

            // Count tools return { count, filters_applied }
            if (toolName is "customer_count" or "order_count")
            {
                var count = result.TryGetProperty("count", out var c) ? c.GetInt32() : 0;
                var entity = toolName == "customer_count" ? "customer" : "order";
                return count == 1
                    ? $"There is 1 {entity} matching your criteria."
                    : $"There are {count} {entity}s matching your criteria.";
            }

            // Search tools return { TotalCount, Customers/Orders, HasNextPage, ... }
            if (toolName == "customer_search")
                return SummariseCustomers(result);

            if (toolName == "order_search")
                return SummariseOrders(result);
        }
        catch { }

        return "I retrieved results from the database but could not format them. Please try again.";
    }

    private static string SummariseCustomers(JsonElement result)
    {
        var total = result.TryGetProperty("TotalCount", out var tc) ? tc.GetInt32() : 0;
        var hasNext = result.TryGetProperty("HasNextPage", out var hn) && hn.GetBoolean();

        if (total == 0)
            return "No customers found matching your criteria.";

        var sb = new System.Text.StringBuilder();
        sb.Append($"Found {total} customer{(total != 1 ? "s" : "")} in total.");

        if (result.TryGetProperty("Customers", out var customers) && customers.ValueKind == JsonValueKind.Array)
        {
            var items = customers.EnumerateArray().ToList();
            if (items.Count > 0)
            {
                sb.Append(" Here are the results:\n");
                foreach (var c in items)
                {
                    var name = c.TryGetProperty("Name", out var n) ? n.GetString() : "Unknown";
                    var country = c.TryGetProperty("Country", out var co) ? co.GetString() : "";
                    var status = c.TryGetProperty("Status", out var s) ? s.GetString() : "";
                    sb.Append($"\n- {name} ({country}, {status})");
                }
            }
        }

        if (hasNext)
            sb.Append("\n\nThere are more results available. Ask for the next page to see more.");

        return sb.ToString();
    }

    private static string SummariseOrders(JsonElement result)
    {
        var total = result.TryGetProperty("TotalCount", out var tc) ? tc.GetInt32() : 0;
        var hasNext = result.TryGetProperty("HasNextPage", out var hn) && hn.GetBoolean();

        if (total == 0)
            return "No orders found matching your criteria.";

        var sb = new System.Text.StringBuilder();
        sb.Append($"Found {total} order{(total != 1 ? "s" : "")} in total.");

        if (result.TryGetProperty("Orders", out var orders) && orders.ValueKind == JsonValueKind.Array)
        {
            var items = orders.EnumerateArray().ToList();
            if (items.Count > 0)
            {
                sb.Append(" Here are the results:\n");
                foreach (var o in items)
                {
                    var customer = o.TryGetProperty("CustomerName", out var cn) ? cn.GetString() : "Unknown";
                    var status = o.TryGetProperty("Status", out var s) ? s.GetString() : "";
                    var amount = o.TryGetProperty("TotalAmount", out var a) ? a.GetDecimal().ToString("C") : "";
                    sb.Append($"\n- {customer}: {status} {amount}");
                }
            }
        }

        if (hasNext)
            sb.Append("\n\nThere are more results available. Ask for the next page to see more.");

        return sb.ToString();
    }

    private static bool TryGetRole(JsonElement msg, out string role)
    {
        if (msg.TryGetProperty("role", out var r) && r.ValueKind == JsonValueKind.String)
        {
            role = r.GetString()!;
            return true;
        }
        role = string.Empty;
        return false;
    }
}

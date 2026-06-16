using System.Text.Json;
using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Application.Services;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Tools;

public class CustomerSearchTool : IAiTool
{
    private readonly ICustomerService _service;

    public CustomerSearchTool(ICustomerService service) => _service = service;

    public string Name => "customer_search";
    public string Description => "Search and filter customers from the enterprise database. Supports filtering by name, country, status, creation date, and premium status.";

    public JsonElement InputSchema => JsonSerializer.SerializeToElement(new
    {
        type = "object",
        properties = new
        {
            name = new { type = "string", description = "Customer name (partial match)" },
            country = new { type = "string", description = "Country name" },
            status = new { type = "string", @enum = new[] { "Active", "Inactive", "Suspended" }, description = "Customer status" },
            created_after = new { type = "string", format = "date", description = "Created on or after (YYYY-MM-DD)" },
            created_before = new { type = "string", format = "date", description = "Created on or before (YYYY-MM-DD)" },
            premium_only = new { type = "boolean", description = "Return only premium customers (total purchases > 100,000)" },
            page = new { type = "integer", minimum = 1, @default = 1 },
            page_size = new { type = "integer", minimum = 1, maximum = 500, @default = 100 }
        }
    });

    public async Task<JsonElement> ExecuteAsync(JsonElement parameters, string userId, IEnumerable<string> userRoles, CancellationToken ct)
    {
        var filter = new CustomerSearchFilter(
            Name: parameters.TryGetProperty("name", out var n) ? n.GetString() : null,
            Country: parameters.TryGetProperty("country", out var c) ? c.GetString() : null,
            Status: parameters.TryGetProperty("status", out var s) ? s.GetString() : null,
            CreatedAfter: parameters.TryGetProperty("created_after", out var ca) && DateOnly.TryParse(ca.GetString(), out var cad) ? cad : null,
            CreatedBefore: parameters.TryGetProperty("created_before", out var cb) && DateOnly.TryParse(cb.GetString(), out var cbd) ? cbd : null,
            PremiumOnly: parameters.TryGetProperty("premium_only", out var po) ? po.GetBoolean() : null,
            Page: parameters.TryGetProperty("page", out var pg) ? pg.GetInt32() : 1,
            PageSize: parameters.TryGetProperty("page_size", out var ps) ? Math.Clamp(ps.GetInt32(), 1, 500) : 100
        );

        var result = await _service.SearchAsync(filter, userId, userRoles, ct);
        return JsonSerializer.SerializeToElement(result);
    }
}

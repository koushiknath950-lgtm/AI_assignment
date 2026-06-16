using System.Text.Json;
using DatabaseAssistant.Application.Services;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Tools;

public class CustomerCountTool : IAiTool
{
    private readonly ICustomerService _service;

    public CustomerCountTool(ICustomerService service) => _service = service;

    public string Name => "customer_count";
    public string Description => "Count customers matching the specified filters. Use this for 'how many customers' questions.";

    public JsonElement InputSchema => JsonSerializer.SerializeToElement(new
    {
        type = "object",
        properties = new
        {
            name = new { type = "string" },
            country = new { type = "string" },
            status = new { type = "string", @enum = new[] { "Active", "Inactive", "Suspended" } },
            created_after = new { type = "string", format = "date" },
            created_before = new { type = "string", format = "date" },
            premium_only = new { type = "boolean" }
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
            PremiumOnly: parameters.TryGetProperty("premium_only", out var po) ? po.GetBoolean() : null
        );

        var count = await _service.CountAsync(filter, userId, userRoles, ct);
        var filtersApplied = new List<string>();
        if (filter.Country != null) filtersApplied.Add($"country={filter.Country}");
        if (filter.Status != null) filtersApplied.Add($"status={filter.Status}");
        if (filter.PremiumOnly == true) filtersApplied.Add("premium_only=true");

        return JsonSerializer.SerializeToElement(new { count, filters_applied = filtersApplied });
    }
}

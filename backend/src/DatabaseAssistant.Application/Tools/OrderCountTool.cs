using System.Text.Json;
using DatabaseAssistant.Application.Services;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Tools;

public class OrderCountTool : IAiTool
{
    private readonly IOrderService _service;

    public OrderCountTool(IOrderService service) => _service = service;

    public string Name => "order_count";
    public string Description => "Count orders matching the specified filters.";

    public JsonElement InputSchema => JsonSerializer.SerializeToElement(new
    {
        type = "object",
        properties = new
        {
            customer_name = new { type = "string" },
            status = new { type = "string", @enum = new[] { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" } },
            order_date_from = new { type = "string", format = "date" },
            order_date_to = new { type = "string", format = "date" }
        }
    });

    public async Task<JsonElement> ExecuteAsync(JsonElement parameters, string userId, IEnumerable<string> userRoles, CancellationToken ct)
    {
        var filter = new OrderSearchFilter(
            CustomerName: parameters.TryGetProperty("customer_name", out var cn) ? cn.GetString() : null,
            Status: parameters.TryGetProperty("status", out var s) ? s.GetString() : null,
            OrderDateFrom: parameters.TryGetProperty("order_date_from", out var df) && DateOnly.TryParse(df.GetString(), out var dfd) ? dfd : null,
            OrderDateTo: parameters.TryGetProperty("order_date_to", out var dt) && DateOnly.TryParse(dt.GetString(), out var dtd) ? dtd : null
        );

        var count = await _service.CountAsync(filter, userId, userRoles, ct);
        var filtersApplied = new List<string>();
        if (filter.CustomerName != null) filtersApplied.Add($"customer_name={filter.CustomerName}");
        if (filter.Status != null) filtersApplied.Add($"status={filter.Status}");

        return JsonSerializer.SerializeToElement(new { count, filters_applied = filtersApplied });
    }
}

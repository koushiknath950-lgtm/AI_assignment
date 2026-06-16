using System.Text.Json;
using DatabaseAssistant.Application.Services;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Tools;

public class OrderSearchTool : IAiTool
{
    private readonly IOrderService _service;

    public OrderSearchTool(IOrderService service) => _service = service;

    public string Name => "order_search";
    public string Description => "Search and filter orders from the enterprise database. Supports filtering by customer, status, date range, and amount.";

    public JsonElement InputSchema => JsonSerializer.SerializeToElement(new
    {
        type = "object",
        properties = new
        {
            customer_id = new { type = "string", format = "uuid" },
            customer_name = new { type = "string", description = "Customer name (partial match)" },
            status = new { type = "string", @enum = new[] { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" } },
            order_date_from = new { type = "string", format = "date" },
            order_date_to = new { type = "string", format = "date" },
            min_amount = new { type = "number" },
            page = new { type = "integer", minimum = 1, @default = 1 },
            page_size = new { type = "integer", minimum = 1, maximum = 500, @default = 100 }
        }
    });

    public async Task<JsonElement> ExecuteAsync(JsonElement parameters, string userId, IEnumerable<string> userRoles, CancellationToken ct)
    {
        var filter = new OrderSearchFilter(
            CustomerId: parameters.TryGetProperty("customer_id", out var cid) && Guid.TryParse(cid.GetString(), out var g) ? g : null,
            CustomerName: parameters.TryGetProperty("customer_name", out var cn) ? cn.GetString() : null,
            Status: parameters.TryGetProperty("status", out var s) ? s.GetString() : null,
            OrderDateFrom: parameters.TryGetProperty("order_date_from", out var df) && DateOnly.TryParse(df.GetString(), out var dfd) ? dfd : null,
            OrderDateTo: parameters.TryGetProperty("order_date_to", out var dt) && DateOnly.TryParse(dt.GetString(), out var dtd) ? dtd : null,
            MinAmount: parameters.TryGetProperty("min_amount", out var ma) ? ma.GetDecimal() : null,
            Page: parameters.TryGetProperty("page", out var pg) ? pg.GetInt32() : 1,
            PageSize: parameters.TryGetProperty("page_size", out var ps) ? Math.Clamp(ps.GetInt32(), 1, 500) : 100
        );

        var result = await _service.SearchAsync(filter, userId, userRoles, ct);
        return JsonSerializer.SerializeToElement(result);
    }
}

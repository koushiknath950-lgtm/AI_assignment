using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Domain.Entities;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repo;
    private readonly IPermissionService _permissions;
    private const int OverSizeWarningThreshold = 10_000;

    public OrderService(IOrderRepository repo, IPermissionService permissions)
    {
        _repo = repo;
        _permissions = permissions;
    }

    public async Task<OrderSearchResult> SearchAsync(OrderSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct)
    {
        var rolesList = userRoles as IReadOnlyList<string> ?? userRoles.ToList();
        var allowedFields = _permissions.GetAllowedFields("Order", rolesList);

        var total = await _repo.CountAsync(filter, ct);
        if (total > OverSizeWarningThreshold)
            return new OrderSearchResult(total, filter.Page, filter.PageSize, false, [], "Result set too large. Please add more filters.");

        var (items, count) = await _repo.SearchAsync(filter, ct);
        var summaries = items.Select(o => new OrderSummary(
            o.Id, o.Customer?.Name ?? string.Empty, o.Status.ToString(),
            allowedFields.Contains("TotalAmount") ? o.TotalAmount : 0,
            o.OrderDate
        )).ToList();

        return new OrderSearchResult(count, filter.Page, filter.PageSize, (filter.Page * filter.PageSize) < count, summaries);
    }

    public async Task<int> CountAsync(OrderSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct)
        => await _repo.CountAsync(filter, ct);
}

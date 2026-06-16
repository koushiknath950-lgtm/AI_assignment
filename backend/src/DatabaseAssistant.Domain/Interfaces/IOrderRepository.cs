using DatabaseAssistant.Domain.Entities;

namespace DatabaseAssistant.Domain.Interfaces;

public record OrderSearchFilter(
    Guid? CustomerId = null,
    string? CustomerName = null,
    string? Status = null,
    DateOnly? OrderDateFrom = null,
    DateOnly? OrderDateTo = null,
    decimal? MinAmount = null,
    int Page = 1,
    int PageSize = 100
);

public interface IOrderRepository
{
    Task<(IReadOnlyList<Order> Items, int TotalCount)> SearchAsync(OrderSearchFilter filter, CancellationToken ct = default);
    Task<int> CountAsync(OrderSearchFilter filter, CancellationToken ct = default);
}

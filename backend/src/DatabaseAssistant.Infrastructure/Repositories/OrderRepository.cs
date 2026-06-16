using DatabaseAssistant.Domain.Entities;
using DatabaseAssistant.Domain.Interfaces;
using DatabaseAssistant.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DatabaseAssistant.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly EnterpriseReadDbContext _db;

    public OrderRepository(EnterpriseReadDbContext db) => _db = db;

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> SearchAsync(OrderSearchFilter filter, CancellationToken ct)
    {
        var query = BuildQuery(filter);
        var total = await query.CountAsync(ct);
        var page = Math.Max(1, filter.Page);
        var size = Math.Clamp(filter.PageSize, 1, 500);
        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * size)
            .Take(size)
            .Include(o => o.Customer)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<int> CountAsync(OrderSearchFilter filter, CancellationToken ct)
        => await BuildQuery(filter).CountAsync(ct);

    private IQueryable<Order> BuildQuery(OrderSearchFilter f)
    {
        var q = _db.Orders.AsNoTracking();

        if (f.CustomerId.HasValue)
            q = q.Where(o => o.CustomerId == f.CustomerId.Value);

        if (!string.IsNullOrWhiteSpace(f.CustomerName))
            q = q.Where(o => o.Customer.Name.Contains(f.CustomerName));

        if (!string.IsNullOrWhiteSpace(f.Status) && Enum.TryParse<OrderStatus>(f.Status, true, out var status))
            q = q.Where(o => o.Status == status);

        if (f.OrderDateFrom.HasValue)
        {
            var dt = f.OrderDateFrom.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(o => o.OrderDate >= dt);
        }

        if (f.OrderDateTo.HasValue)
        {
            var dt = f.OrderDateTo.Value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            q = q.Where(o => o.OrderDate <= dt);
        }

        if (f.MinAmount.HasValue)
            q = q.Where(o => o.TotalAmount >= f.MinAmount.Value);

        return q;
    }
}

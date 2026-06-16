using DatabaseAssistant.Domain.Entities;
using DatabaseAssistant.Domain.Interfaces;
using DatabaseAssistant.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DatabaseAssistant.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly EnterpriseReadDbContext _db;

    public CustomerRepository(EnterpriseReadDbContext db) => _db = db;

    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> SearchAsync(CustomerSearchFilter filter, CancellationToken ct)
    {
        var query = BuildQuery(filter);
        var total = await query.CountAsync(ct);
        var page = Math.Max(1, filter.Page);
        var size = Math.Clamp(filter.PageSize, 1, 500);
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .Include(c => c.Orders)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<int> CountAsync(CustomerSearchFilter filter, CancellationToken ct)
        => await BuildQuery(filter).CountAsync(ct);

    private IQueryable<Customer> BuildQuery(CustomerSearchFilter f)
    {
        var q = _db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(f.Name))
            q = q.Where(c => c.Name.Contains(f.Name));

        if (!string.IsNullOrWhiteSpace(f.Country))
            q = q.Where(c => c.Country == f.Country);

        if (!string.IsNullOrWhiteSpace(f.Status) && Enum.TryParse<CustomerStatus>(f.Status, true, out var status))
            q = q.Where(c => c.Status == status);

        if (f.CreatedAfter.HasValue)
        {
            var dt = f.CreatedAfter.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(c => c.CreatedAt >= dt);
        }

        if (f.CreatedBefore.HasValue)
        {
            var dt = f.CreatedBefore.Value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            q = q.Where(c => c.CreatedAt <= dt);
        }

        if (f.PremiumOnly == true)
            q = q.Where(c => c.TotalPurchaseAmount > 100_000);

        return q;
    }
}

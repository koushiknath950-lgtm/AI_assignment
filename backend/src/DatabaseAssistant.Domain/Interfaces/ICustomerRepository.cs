using DatabaseAssistant.Domain.Entities;

namespace DatabaseAssistant.Domain.Interfaces;

public record CustomerSearchFilter(
    string? Name = null,
    string? Country = null,
    string? Status = null,
    DateOnly? CreatedAfter = null,
    DateOnly? CreatedBefore = null,
    bool? PremiumOnly = null,
    int Page = 1,
    int PageSize = 100
);

public interface ICustomerRepository
{
    Task<(IReadOnlyList<Customer> Items, int TotalCount)> SearchAsync(CustomerSearchFilter filter, CancellationToken ct = default);
    Task<int> CountAsync(CustomerSearchFilter filter, CancellationToken ct = default);
}

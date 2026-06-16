using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Domain.Entities;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;
    private readonly IPermissionService _permissions;
    private const int OverSizeWarningThreshold = 10_000;

    public CustomerService(ICustomerRepository repo, IPermissionService permissions)
    {
        _repo = repo;
        _permissions = permissions;
    }

    public async Task<CustomerSearchResult> SearchAsync(CustomerSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct)
    {
        var rolesList = userRoles as IReadOnlyList<string> ?? userRoles.ToList();
        var allowedFields = _permissions.GetAllowedFields("Customer", rolesList);

        var total = await _repo.CountAsync(filter, ct);
        if (total > OverSizeWarningThreshold)
            return new CustomerSearchResult(total, filter.Page, filter.PageSize, false, [], "Result set too large. Please add more filters to narrow results.");

        var (items, count) = await _repo.SearchAsync(filter, ct);
        var summaries = items.Select(c => new CustomerSummary(
            c.Id, c.Name, c.Country, c.Status.ToString(), c.CreatedAt,
            allowedFields.Contains("TotalPurchaseAmount") ? c.TotalPurchaseAmount : null
        )).ToList();

        return new CustomerSearchResult(count, filter.Page, filter.PageSize, (filter.Page * filter.PageSize) < count, summaries);
    }

    public async Task<int> CountAsync(CustomerSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct)
        => await _repo.CountAsync(filter, ct);
}

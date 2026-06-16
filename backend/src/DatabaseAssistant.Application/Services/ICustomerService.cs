using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Services;

public interface ICustomerService
{
    Task<CustomerSearchResult> SearchAsync(CustomerSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct = default);
    Task<int> CountAsync(CustomerSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct = default);
}

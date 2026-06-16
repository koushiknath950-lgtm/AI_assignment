using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Services;

public interface IOrderService
{
    Task<OrderSearchResult> SearchAsync(OrderSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct = default);
    Task<int> CountAsync(OrderSearchFilter filter, string userId, IEnumerable<string> userRoles, CancellationToken ct = default);
}

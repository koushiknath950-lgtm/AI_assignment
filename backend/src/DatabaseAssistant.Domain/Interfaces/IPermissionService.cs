namespace DatabaseAssistant.Domain.Interfaces;

public record PermissionResult(bool IsAllowed, string? DeniedReason = null);

public interface IPermissionService
{
    PermissionResult EnsureAccess(string userId, string entity, IEnumerable<string> requestedFields, IEnumerable<string> userRoles);
    IReadOnlyList<string> GetAllowedFields(string entity, IEnumerable<string> userRoles);
}

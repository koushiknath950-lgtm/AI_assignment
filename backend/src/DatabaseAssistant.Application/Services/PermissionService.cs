using DatabaseAssistant.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace DatabaseAssistant.Application.Services;

public class FieldAccessPoliciesConfig
{
    public Dictionary<string, EntityPolicy> Policies { get; set; } = new();
}

public class EntityPolicy
{
    public List<string> DefaultAllowedFields { get; set; } = [];
    public Dictionary<string, List<string>> RestrictedFields { get; set; } = new();
}

public class PermissionService : IPermissionService
{
    private readonly FieldAccessPoliciesConfig _config;

    public PermissionService(IOptions<FieldAccessPoliciesConfig> options)
        => _config = options.Value;

    public PermissionResult EnsureAccess(string userId, string entity, IEnumerable<string> requestedFields, IEnumerable<string> userRoles)
    {
        if (!_config.Policies.TryGetValue(entity, out var policy))
            return new PermissionResult(false, $"Entity '{entity}' is not accessible.");

        var roles = userRoles.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var field in requestedFields)
        {
            if (policy.RestrictedFields.TryGetValue(field, out var allowedRoles) &&
                !allowedRoles.Any(r => roles.Contains(r)))
                return new PermissionResult(false, $"You don't have permission to access field '{field}'.");
        }
        return new PermissionResult(true);
    }

    public IReadOnlyList<string> GetAllowedFields(string entity, IEnumerable<string> userRoles)
    {
        if (!_config.Policies.TryGetValue(entity, out var policy))
            return [];

        var roles = userRoles.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var allowed = new List<string>(policy.DefaultAllowedFields);
        foreach (var (field, allowedRoles) in policy.RestrictedFields)
            if (allowedRoles.Any(r => roles.Contains(r)))
                allowed.Add(field);
        return allowed;
    }
}

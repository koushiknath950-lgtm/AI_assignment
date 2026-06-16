using System.Text.Json;

namespace DatabaseAssistant.Application.Tools;

public interface IAiTool
{
    string Name { get; }
    string Description { get; }
    JsonElement InputSchema { get; }
    Task<JsonElement> ExecuteAsync(JsonElement parameters, string userId, IEnumerable<string> userRoles, CancellationToken ct = default);
}

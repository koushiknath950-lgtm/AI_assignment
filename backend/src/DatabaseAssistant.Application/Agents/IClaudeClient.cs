using System.Text.Json;

namespace DatabaseAssistant.Application.Agents;

public interface IClaudeClient
{
    Task<JsonElement> SendAsync(List<object> messages, List<object> tools, CancellationToken ct);
}

using System.Text.Json;

namespace DatabaseAssistant.Application.Tools;

public class ToolRegistry
{
    private readonly Dictionary<string, IAiTool> _tools;

    public ToolRegistry(IEnumerable<IAiTool> tools)
    {
        _tools = tools.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<IAiTool> All => [.. _tools.Values];

    public IAiTool? Get(string name) =>
        _tools.TryGetValue(name, out var tool) ? tool : null;

    public JsonElement BuildClaudeToolsArray()
    {
        var array = _tools.Values.Select(t => new
        {
            name = t.Name,
            description = t.Description,
            input_schema = t.InputSchema
        });
        return JsonSerializer.SerializeToElement(array);
    }
}

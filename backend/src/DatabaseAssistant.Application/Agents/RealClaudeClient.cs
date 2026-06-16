using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DatabaseAssistant.Application.Agents;

public class RealClaudeClient : IClaudeClient
{
    private readonly AnthropicSettings _settings;
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<RealClaudeClient> _logger;

    private const string ApiBase = "https://api.anthropic.com/v1/messages";
    private const string ApiVersion = "2023-06-01";
    private const string SystemPrompt =
        "You are an enterprise database assistant. Answer ONLY using data returned by the available tools. " +
        "Never include raw SQL, database table names, schema names, or internal field names in your responses. " +
        "If no matching records are found, clearly state that. If a request is ambiguous, ask for clarification. " +
        "When results include pagination metadata, inform the user of the total count and whether more pages exist.";

    public RealClaudeClient(
        IOptions<AnthropicSettings> settings,
        IHttpClientFactory httpFactory,
        ILogger<RealClaudeClient> logger)
    {
        _settings = settings.Value;
        _httpFactory = httpFactory;
        _logger = logger;
    }

    public async Task<JsonElement> SendAsync(List<object> messages, List<object> tools, CancellationToken ct)
    {
        var payload = new
        {
            model = _settings.Model,
            max_tokens = 4096,
            system = SystemPrompt,
            messages,
            tools
        };

        var json = JsonSerializer.Serialize(payload);
        using var http = _httpFactory.CreateClient("anthropic");
        using var req = new HttpRequestMessage(HttpMethod.Post, ApiBase)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        req.Headers.Add("x-api-key", _settings.ApiKey);
        req.Headers.Add("anthropic-version", ApiVersion);

        using var resp = await http.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogError("Anthropic API error {Status}: {Body}", (int)resp.StatusCode, body);
            throw new InvalidOperationException($"Anthropic API returned {(int)resp.StatusCode}");
        }

        return JsonDocument.Parse(body).RootElement;
    }
}

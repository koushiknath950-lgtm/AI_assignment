using System.Text.Json;
using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Domain.Entities;
using DatabaseAssistant.Domain.Interfaces;

namespace DatabaseAssistant.Application.Services;

public class ConversationService
{
    private readonly IConversationRepository _repo;

    public ConversationService(IConversationRepository repo) => _repo = repo;

    public async Task<Conversation> GetOrCreateAsync(Guid? conversationId, string userId, CancellationToken ct)
    {
        if (conversationId.HasValue)
        {
            var existing = await _repo.GetByIdAsync(conversationId.Value, ct);
            if (existing != null && !existing.IsExpired)
            {
                await _repo.TouchAsync(existing.Id, ct);
                return existing;
            }
        }
        return await _repo.CreateAsync(userId, ct);
    }

    public Task AppendUserMessageAsync(Guid conversationId, string text, CancellationToken ct)
    {
        var content = JsonSerializer.Serialize(new[] { new { type = "text", text } });
        return _repo.AppendMessageAsync(conversationId, MessageRole.User, content, ct);
    }

    public Task AppendAssistantMessageAsync(Guid conversationId, string text, CancellationToken ct)
    {
        var content = JsonSerializer.Serialize(new[] { new { type = "text", text } });
        return _repo.AppendMessageAsync(conversationId, MessageRole.Assistant, content, ct);
    }

    public async Task<IReadOnlyList<ConversationMessage>> LoadHistoryAsync(Guid conversationId, CancellationToken ct)
        => await _repo.GetMessagesAsync(conversationId, ct);

    public async Task<ConversationHistoryResponse> GetHistoryResponseAsync(Guid conversationId, CancellationToken ct)
    {
        var messages = await _repo.GetMessagesAsync(conversationId, ct);
        var items = messages.Select(m => new HistoryMessage(
            m.Role.ToString().ToLower(),
            TryExtractText(m.Content),
            m.CreatedAt
        )).ToList();
        return new ConversationHistoryResponse(conversationId, items);
    }

    private static string TryExtractText(string contentJson)
    {
        try
        {
            var blocks = JsonSerializer.Deserialize<JsonElement[]>(contentJson);
            var textBlock = blocks?.FirstOrDefault(b => b.TryGetProperty("type", out var t) && t.GetString() == "text");
            return textBlock?.TryGetProperty("text", out var txt) == true ? txt.GetString() ?? contentJson : contentJson;
        }
        catch { return contentJson; }
    }
}

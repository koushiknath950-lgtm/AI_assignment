using DatabaseAssistant.Domain.Entities;

namespace DatabaseAssistant.Domain.Interfaces;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Conversation> CreateAsync(string userId, CancellationToken ct = default);
    Task AppendMessageAsync(Guid conversationId, MessageRole role, string contentJson, CancellationToken ct = default);
    Task<IReadOnlyList<ConversationMessage>> GetMessagesAsync(Guid conversationId, CancellationToken ct = default);
    Task TouchAsync(Guid conversationId, CancellationToken ct = default);
    Task MarkExpiredAsync(DateTimeOffset inactiveSince, CancellationToken ct = default);
}

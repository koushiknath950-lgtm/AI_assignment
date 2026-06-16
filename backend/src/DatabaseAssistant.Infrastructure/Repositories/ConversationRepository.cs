using DatabaseAssistant.Domain.Entities;
using DatabaseAssistant.Domain.Interfaces;
using DatabaseAssistant.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DatabaseAssistant.Infrastructure.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly ConversationDbContext _db;

    public ConversationRepository(ConversationDbContext db) => _db = db;

    public async Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Conversations.FirstOrDefaultAsync(c => c.Id == id && !c.IsExpired, ct);

    public async Task<Conversation> CreateAsync(string userId, CancellationToken ct)
    {
        var conv = new Conversation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = DateTimeOffset.UtcNow,
            LastActiveAt = DateTimeOffset.UtcNow
        };
        _db.Conversations.Add(conv);
        await _db.SaveChangesAsync(ct);
        return conv;
    }

    public async Task AppendMessageAsync(Guid conversationId, MessageRole role, string contentJson, CancellationToken ct)
    {
        var next = await _db.ConversationMessages
            .Where(m => m.ConversationId == conversationId)
            .MaxAsync(m => (int?)m.SequenceNumber, ct) ?? 0;

        _db.ConversationMessages.Add(new ConversationMessage
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            Role = role,
            Content = contentJson,
            SequenceNumber = next + 1,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ConversationMessage>> GetMessagesAsync(Guid conversationId, CancellationToken ct)
        => await _db.ConversationMessages
            .Where(m => m.ConversationId == conversationId)
            .OrderBy(m => m.SequenceNumber)
            .ToListAsync(ct);

    public async Task TouchAsync(Guid conversationId, CancellationToken ct)
    {
        await _db.Conversations
            .Where(c => c.Id == conversationId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.LastActiveAt, DateTimeOffset.UtcNow), ct);
    }

    public async Task MarkExpiredAsync(DateTimeOffset inactiveSince, CancellationToken ct)
    {
        await _db.Conversations
            .Where(c => !c.IsExpired && c.LastActiveAt < inactiveSince)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.IsExpired, true), ct);
    }
}

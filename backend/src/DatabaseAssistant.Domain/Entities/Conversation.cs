namespace DatabaseAssistant.Domain.Entities;

public class Conversation
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset LastActiveAt { get; set; }
    public bool IsExpired { get; set; }
    public ICollection<ConversationMessage> Messages { get; set; } = [];
}

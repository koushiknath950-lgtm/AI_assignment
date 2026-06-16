namespace DatabaseAssistant.Domain.Entities;

public enum MessageRole { User = 1, Assistant = 2 }

public class ConversationMessage
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public MessageRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Conversation Conversation { get; set; } = null!;
}

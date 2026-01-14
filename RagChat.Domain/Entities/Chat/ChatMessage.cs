using RagChat.Domain.Common;
using RagChat.Domain.Enums;

namespace RagChat.Domain.Entities;

public class ChatMessage : BaseEntity<Guid>
{
    public Guid ChatSessionId { get; set; }
    
    public string Content { get; set; } = default!;
    public MessageSender Sender { get; set; }
    
    public int TokenUsage { get; set; }
    
    public ICollection<Citation> Citations { get; set; } = new List<Citation>();
    public ChatSession ChatSession { get; set; } = default!;
}

using RagChat.Domain.Common;
using RagChat.Domain.Entities.Identity;

namespace RagChat.Domain.Entities;

public class ChatSession : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public Guid WorkspaceId { get; set; }
    public string Title { get; set; } = "New Chat";
    
    public virtual User User { get; set; } = default!;
    public virtual Workspace.Workspace Workspace { get; set; } = default!;
    public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
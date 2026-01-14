using RagChat.Domain.Common;

namespace RagChat.Domain.Entities.Workspace;

public class Workspace : BaseEntity<Guid>
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;

    public ICollection<WorkspaceUser> Users { get; set; } = new List<WorkspaceUser>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
}

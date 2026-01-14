using RagChat.Domain.Common;
using RagChat.Domain.Entities.Identity;
using RagChat.Domain.Enums;

namespace RagChat.Domain.Entities.Workspace;

public class WorkspaceUser : BaseEntity<Guid>
{
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = default!;

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public WorkspaceRole Role { get; set; }
}

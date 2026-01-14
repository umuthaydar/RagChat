using RagChat.Domain.Common;
using RagChat.Domain.Entities.Identity;
using RagChat.Domain.Enums;

namespace RagChat.Domain.Entities;

public class Notification : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public Guid? RelatedEntityId { get; set; }

    public virtual User User { get; set; } = default!;
}
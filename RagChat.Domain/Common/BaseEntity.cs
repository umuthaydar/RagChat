namespace RagChat.Domain.Common;

public class BaseEntity<TId> : IEntity<TId>, IAuditableEntity where TId : notnull
{
    public TId Id { get; set; } = default!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
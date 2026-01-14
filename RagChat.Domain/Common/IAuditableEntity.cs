namespace RagChat.Domain.Common;

public interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; set; }
    DateTimeOffset? UpdatedAt { get; set; }
    
    Guid? CreatedBy { get; set; }
    Guid? UpdatedBy { get; set; }
}

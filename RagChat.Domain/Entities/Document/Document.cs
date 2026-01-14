using RagChat.Domain.Common;
using RagChat.Domain.Enums;

namespace RagChat.Domain.Entities;

public class Document : BaseEntity<Guid>
{
    public Guid WorkspaceId { get; set; }

    public string Title { get; set; } = default!;
    public string FileName { get; set; } = default!;
    public string StoragePath { get; set; } = default!;
    public long FileSize { get; set; }
    
    public DocumentType DocumentType { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    public string? ErrorMessage { get; set; }

    public virtual Workspace.Workspace Workspace { get; set; } = default!;
    public virtual ICollection<DocumentChunk> Chunks { get; set; } = new List<DocumentChunk>();
}
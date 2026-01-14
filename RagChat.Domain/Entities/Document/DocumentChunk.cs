using Pgvector;
using RagChat.Domain.Common;

namespace RagChat.Domain.Entities;

public class DocumentChunk : BaseEntity<Guid>
{
    public Guid DocumentId { get; set; }
    
    public string Content { get; set; } = default!;
    public int PageNumber { get; set; }
    
    public Vector Embedding { get; set; } = default!; 
    
    public int TokenCount { get; set; }
    
    public Document Document { get; set; } = default!;
    public ChunkMetadata Metadata { get; set; } = new ChunkMetadata();
}

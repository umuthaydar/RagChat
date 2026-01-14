namespace RagChat.Domain.Entities;

public class ChunkMetadata
{
    public int PageNumber { get; set; } 
    public string? SectionTitle { get; set; }
    public string? SourceFilename { get; set; }
}
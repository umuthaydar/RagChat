namespace RagChat.Domain.Entities;

public class Citation
{
    public Guid DocumentId { get; set; }
    public string DocumentTitle { get; set; } = string.Empty;
    public string? PageNumber { get; set; }
}
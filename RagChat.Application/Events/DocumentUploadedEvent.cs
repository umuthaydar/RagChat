namespace RagChat.Application.Events;

public record DocumentUploadedEvent
{
    public Guid DocumentId { get; init; }
    public Guid WorkspaceId { get; init; }
    public Guid UserId { get; init; }
    public string Title { get; init; } = string.Empty;
}
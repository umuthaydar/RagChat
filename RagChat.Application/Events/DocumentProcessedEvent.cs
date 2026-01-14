namespace RagChat.Application.Events;

public record DocumentProcessedEvent
{
    public Guid UserId { get; init; }
    public string DocumentTitle { get; init; } = string.Empty;
    public bool IsSuccess { get; init; }
    public DateTime Timestamp { get; init; }
    public string? ErrorMessage { get; init; }
}
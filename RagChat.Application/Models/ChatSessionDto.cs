namespace RagChat.Application.Models;

public record ChatSessionDto(
    Guid Id,
    string Title,
    DateTimeOffset CreatedAt
);

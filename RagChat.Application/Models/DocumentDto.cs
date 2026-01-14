namespace RagChat.Application.Models;

public record DocumentDto(
    Guid Id,
    string Title,
    string FileName,
    long FileSize,
    string Status,
    string DocumentType,
    DateTimeOffset CreatedAt
);
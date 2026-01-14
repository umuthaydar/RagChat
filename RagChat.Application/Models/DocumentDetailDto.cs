using RagChat.Domain.Enums;

namespace RagChat.Application.Models;

public record DocumentDetailDto(
    Guid Id,
    string Title,
    string FileName,
    long FileSize,
    DocumentType DocumentType,
    DocumentStatus Status,
    int ChunkCount,
    DateTimeOffset CreatedAt,
    string? ErrorMessage
);

using RagChat.Domain.Enums;

namespace RagChat.Application.Models;

public record WorkspaceDto(
    Guid Id,
    string Name,
    string Description,
    WorkspaceRole UserRole,
    DateTimeOffset CreatedAt
);

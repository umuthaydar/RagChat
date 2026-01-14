using RagChat.Domain.Enums;

namespace RagChat.Application.Models;

public record WorkspaceMemberDto(
    Guid UserId,
    string Email,
    string FullName,
    WorkspaceRole Role);

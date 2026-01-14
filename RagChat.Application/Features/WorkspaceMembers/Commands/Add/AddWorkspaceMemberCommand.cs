using RagChat.Domain.Enums;
using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.Add;

public record AddWorkspaceMemberCommand(
    Guid WorkspaceId,
    Guid UserId,
    WorkspaceRole Role) : IRequest<Result>;

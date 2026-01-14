using RagChat.Domain.Enums;
using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.UpdateRole;

public record UpdateWorkspaceMemberRoleCommand(
    Guid WorkspaceId,
    Guid MemberId,
    WorkspaceRole NewRole) : IRequest<Result>;

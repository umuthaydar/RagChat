using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.Remove;

public record RemoveWorkspaceMemberCommand(
    Guid WorkspaceId,
    Guid MemberId) : IRequest<Result>;

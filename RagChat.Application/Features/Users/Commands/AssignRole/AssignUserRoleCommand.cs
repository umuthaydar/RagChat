using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Users.Commands.AssignRole;

public record AssignUserRoleCommand(Guid UserId, string RoleName) : IRequest<Result>;

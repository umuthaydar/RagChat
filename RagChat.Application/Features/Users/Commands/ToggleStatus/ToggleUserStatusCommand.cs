using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Users.Commands.ToggleStatus;

public record ToggleUserStatusCommand(Guid UserId, bool IsActive) : IRequest<Result>;

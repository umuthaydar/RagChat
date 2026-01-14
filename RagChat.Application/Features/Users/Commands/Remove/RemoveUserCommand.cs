using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Users.Commands.Remove;

public record RemoveUserCommand(Guid UserId) : IRequest<Result>;

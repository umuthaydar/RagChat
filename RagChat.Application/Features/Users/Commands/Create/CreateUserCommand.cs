using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Users.Commands.Create;

public record CreateUserCommand(string Email, string Password, string FirstName, string LastName, List<string>? Roles) : IRequest<Result<Guid>>;

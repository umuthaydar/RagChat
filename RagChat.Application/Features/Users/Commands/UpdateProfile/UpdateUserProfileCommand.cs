using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Users.Commands.UpdateProfile;

public record UpdateUserProfileCommand(string UserId, string FirstName, string LastName, string Role) : IRequest<Result>;
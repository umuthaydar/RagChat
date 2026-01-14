using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Users.Queries.GetCurrentUser;

public record GetCurrentUserQuery : IRequest<Result<UserDto>>;
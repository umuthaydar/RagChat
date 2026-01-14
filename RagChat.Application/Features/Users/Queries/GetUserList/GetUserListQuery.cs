using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Users.Queries.GetUserList;

public record GetUserListQuery : PaginationParams, IRequest<PaginatedResult<UserDto>>
{
}
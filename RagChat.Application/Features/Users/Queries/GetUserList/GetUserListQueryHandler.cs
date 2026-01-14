using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Identity;

namespace RagChat.Application.Features.Users.Queries.GetUserList;

public class GetUserListQueryHandler : IRequestHandler<GetUserListQuery, PaginatedResult<UserDto>>
{
    private readonly IReadRepository<User, Guid> _userRepository;

    public GetUserListQueryHandler(IReadRepository<User, Guid> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<PaginatedResult<UserDto>> Handle(GetUserListQuery request, CancellationToken cancellationToken)
    {
        var query = _userRepository.Query().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var term = request.SearchText.Trim().ToLower();
            
            query = query.Where(u => 
                u.FirstName.ToLower().Contains(term) || 
                u.LastName.ToLower().Contains(term) || 
                u.Email!.ToLower().Contains(term) ||
                u.UserRoles.Any(ur => 
                    ur.Role.Name != null &&
                    ur.Role.Name.ToLower().Contains(term)) 
            );
        }

        query = query.OrderByDescending(u => u.CreatedAt);

        var mappedQuery = query.Select(u => new UserDto(
            u.Id,
            u.Email!,
            u.FirstName,
            u.LastName,
            u.FullName,
            u.CreatedAt,
            u.IsActive,
            u.UserRoles.Select(ur => ur.Role.Name ?? string.Empty).FirstOrDefault() == string.Empty 
                ? "User" 
                : u.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "User"
        ));
        
        return await PaginatedResult<UserDto>.CreateAsync(
            mappedQuery, 
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
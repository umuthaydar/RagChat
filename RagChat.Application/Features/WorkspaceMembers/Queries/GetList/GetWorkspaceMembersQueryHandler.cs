using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Workspace;

namespace RagChat.Application.Features.WorkspaceMembers.Queries.GetList;

public class GetWorkspaceMembersQueryHandler : IRequestHandler<GetWorkspaceMembersQuery, PaginatedResult<WorkspaceMemberDto>>
{
    private readonly IReadRepository<WorkspaceUser, Guid> _workspaceUserRepository;

    public GetWorkspaceMembersQueryHandler(IReadRepository<WorkspaceUser, Guid> workspaceUserRepository)
    {
        _workspaceUserRepository = workspaceUserRepository;
    }

    public async Task<PaginatedResult<WorkspaceMemberDto>> Handle(GetWorkspaceMembersQuery request, CancellationToken cancellationToken)
    {
        var query = _workspaceUserRepository.Query()
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.WorkspaceId == request.WorkspaceId);

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var search = request.SearchText.ToLower();
            
            query = query.Where(x => 
                (x.User.Email != null && x.User.Email.ToLower().Contains(search)) || 
                (x.User.FirstName != null && x.User.FirstName.ToLower().Contains(search)) ||
                (x.User.LastName != null && x.User.LastName.ToLower().Contains(search)));
        }

        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            query = query.OrderBy(x => x.Role).ThenBy(x => x.User.FirstName);
        }
        else
        {
            query = request.SortBy.ToLower() switch
            {
                "email" => request.SortDescending 
                    ? query.OrderByDescending(x => x.User.Email ?? "") 
                    : query.OrderBy(x => x.User.Email ?? ""),
                    
                "name" => request.SortDescending 
                    ? query.OrderByDescending(x => x.User.FirstName ?? "") 
                    : query.OrderBy(x => x.User.FirstName ?? ""),
                    
                "role" => request.SortDescending 
                    ? query.OrderByDescending(x => x.Role) 
                    : query.OrderBy(x => x.Role),
                    
                _ => query.OrderBy(x => x.Role)
            };
        }

        var dtoQuery = query.Select(x => new WorkspaceMemberDto(
            x.UserId,
            x.User.Email ?? "",
            $"{x.User.FirstName ?? ""} {x.User.LastName ?? ""}".Trim(),
            x.Role
        ));

        return await PaginatedResult<WorkspaceMemberDto>.CreateAsync(
            dtoQuery, 
            request.PageNumber, 
            request.PageSize,
            cancellationToken);
    }
}

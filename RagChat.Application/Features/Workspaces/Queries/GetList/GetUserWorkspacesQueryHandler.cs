using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Workspace;

namespace RagChat.Application.Features.Workspaces.Queries.GetList;

public class GetUserWorkspacesQueryHandler : IRequestHandler<GetUserWorkspacesQuery, PaginatedResult<WorkspaceDto>>
{
    private readonly IReadRepository<Workspace, Guid> _readRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetUserWorkspacesQueryHandler(IReadRepository<Workspace, Guid> readRepository, ICurrentUserService currentUserService)
    {
        _readRepository = readRepository;
         _currentUserService = currentUserService;
    }

    public async Task<PaginatedResult<WorkspaceDto>> Handle(GetUserWorkspacesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var query = _readRepository.Query()
            .AsNoTracking()
            .Where(w => w.Users.Any(u => u.UserId == userId));

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var search = request.SearchText.ToLower();
            query = query.Where(w => w.Name.ToLower().Contains(search) || 
                                     w.Description.ToLower().Contains(search));
        }

        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            query = query.OrderByDescending(w => w.CreatedAt);
        }
        else
        {
            query = request.SortBy.ToLower() switch
            {
                "name" => request.SortDescending ? query.OrderByDescending(w => w.Name) : query.OrderBy(w => w.Name),
                "createdat" => request.SortDescending ? query.OrderByDescending(w => w.CreatedAt) : query.OrderBy(w => w.CreatedAt),
                _ => query.OrderByDescending(w => w.CreatedAt)
            };
        }

        var dtoQuery = query.Select(w => new WorkspaceDto(
            w.Id,
            w.Name,
            w.Description,
            w.Users.Where(u => u.UserId == userId)
                   .Select(u => u.Role)
                   .FirstOrDefault(), 
            w.CreatedAt
        ));


        return await PaginatedResult<WorkspaceDto>.CreateAsync(
            dtoQuery, 
            request.PageNumber, 
            request.PageSize,
            cancellationToken);
    }
}
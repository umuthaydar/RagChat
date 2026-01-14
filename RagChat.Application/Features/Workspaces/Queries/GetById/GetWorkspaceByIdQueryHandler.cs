using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Workspace;

namespace RagChat.Application.Features.Workspaces.Queries.GetById;

public class GetWorkspaceByIdQueryHandler : IRequestHandler<GetWorkspaceByIdQuery, Result<WorkspaceDto>>
{
    private readonly IReadRepository<Workspace, Guid> _readRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetWorkspaceByIdQueryHandler(IReadRepository<Workspace, Guid> readRepository, ICurrentUserService currentUserService)
    {
        _readRepository = readRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<WorkspaceDto>> Handle(GetWorkspaceByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var workspaceDto = await _readRepository.Query()
            .AsNoTracking()
            .Where(w => w.Id == request.Id)
            .Select(w => new WorkspaceDto(
                w.Id,
                w.Name,
                w.Description,
                w.Users.Where(u => u.UserId == userId)
                       .Select(u => u.Role)
                       .FirstOrDefault(),
                w.CreatedAt
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (workspaceDto == null)
        {
            return Result<WorkspaceDto>.Failure(Error.NotFound("Workspace", request.Id));
        }

        return Result<WorkspaceDto>.Success(workspaceDto);
    }
}

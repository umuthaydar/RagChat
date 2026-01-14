using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities.Workspace;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.Workspaces.Commands.Delete;

public class DeleteWorkspaceCommandHandler : IRequestHandler<DeleteWorkspaceCommand, Result>
{
    private readonly IWriteRepository<Workspace, Guid> _writeRepository;
    private readonly IReadRepository<Workspace, Guid> _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public DeleteWorkspaceCommandHandler(
        IWriteRepository<Workspace, Guid> writeRepository,
        IReadRepository<Workspace, Guid> readRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(DeleteWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return Result.Failure(Error.Unauthorized());
        }

        var workspace = await _readRepository.Query()
            .Include(w => w.Users)
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        if (workspace == null)
        {
            return Result.Failure(Error.NotFound("Workspace", request.Id));
        }

        var userMembership = workspace.Users.FirstOrDefault(u => u.UserId == userId.Value);

        if (userMembership == null || userMembership.Role != WorkspaceRole.Owner)
        {
            return Result.Failure(Error.Forbidden("You do not have permission to delete this workspace. Only the Owner can delete it."));
        }

        _writeRepository.Remove(workspace);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"workspaces_user_{userId}_", cancellationToken);
        
        await _cacheService.RemoveAsync($"workspace_detail_{request.Id}", cancellationToken);

        return Result.Success();
    }
}
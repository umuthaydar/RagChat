using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities.Workspace;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.Workspaces.Commands.Create;

public class CreateWorkspaceCommandHandler : IRequestHandler<CreateWorkspaceCommand, Result<Guid>>
{
    private readonly IWriteRepository<Workspace, Guid> _writeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ICacheService _cacheService;

    public CreateWorkspaceCommandHandler(
        IWriteRepository<Workspace, Guid> writeRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ICacheService cacheService)
    {
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId == null)
        {
            return Result<Guid>.Failure(Error.Unauthorized());
        }

        var workspace = new Workspace
        {
            Name = request.Name,
            Description = request.Description,
        };

        workspace.Users.Add(new WorkspaceUser
        {
            UserId = userId.Value,
            Role = WorkspaceRole.Owner,
        });

        await _writeRepository.AddAsync(workspace);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        await _cacheService.RemoveByPrefixAsync($"workspaces_user_{userId}_", cancellationToken);

        return Result<Guid>.Success(workspace.Id);
    }
}
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities.Identity;
using RagChat.Domain.Entities.Workspace;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.Add;

public class AddWorkspaceMemberCommandHandler : IRequestHandler<AddWorkspaceMemberCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IReadRepository<User, Guid> _userRepository;
    private readonly IReadRepository<WorkspaceUser, Guid> _workspaceUserRepository;
    private readonly IWriteRepository<WorkspaceUser, Guid> _workspaceUserWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public AddWorkspaceMemberCommandHandler(
        ICurrentUserService currentUserService,
        IReadRepository<User, Guid> userRepository,
        IReadRepository<WorkspaceUser, Guid> workspaceUserRepository,
        IWriteRepository<WorkspaceUser, Guid> workspaceUserWriteRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _currentUserService = currentUserService;
        _userRepository = userRepository;
        _workspaceUserRepository = workspaceUserRepository;
        _workspaceUserWriteRepository = workspaceUserWriteRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(AddWorkspaceMemberCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;
        if (currentUserId is null) return Result.Failure(Error.Unauthorized());

        var requesterMembership = await _workspaceUserRepository.GetAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.UserId == currentUserId.Value,
            cancellationToken: cancellationToken);

        if (requesterMembership is null || 
           (requesterMembership.Role != WorkspaceRole.Owner && requesterMembership.Role != WorkspaceRole.Admin))
        {
            return Result.Failure(Error.Forbidden("You do not have permission to add members to this workspace."));
        }

        var targetUser = await _userRepository.GetByIdAsync(request.UserId, tracking: false, cancellationToken);
        if (targetUser is null)
        {
            return Result.Failure(Error.NotFound("User", request.UserId));
        }

        var exists = await _workspaceUserRepository.AnyAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.UserId == request.UserId,
            cancellationToken: cancellationToken);

        if (exists)
        {
            return Result.Failure(new Error("Workspace.MemberExists", "User is already a member of this workspace."));
        }

        var workspaceUser = new WorkspaceUser
        {
            WorkspaceId = request.WorkspaceId,
            UserId = request.UserId,
            Role = request.Role,
        };

        await _workspaceUserWriteRepository.AddAsync(workspaceUser, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        await _cacheService.RemoveByPrefixAsync($"workspace_members_{request.WorkspaceId}_", cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"workspaces_user_{request.UserId}_", cancellationToken);

        return Result.Success();
    }
}
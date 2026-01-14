using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities.Workspace;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.Remove;

public class RemoveWorkspaceMemberCommandHandler : IRequestHandler<RemoveWorkspaceMemberCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IReadRepository<WorkspaceUser, Guid> _workspaceUserRepository;
    private readonly IWriteRepository<WorkspaceUser, Guid> _workspaceUserWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public RemoveWorkspaceMemberCommandHandler(
        ICurrentUserService currentUserService,
        IReadRepository<WorkspaceUser, Guid> workspaceUserRepository,
        IWriteRepository<WorkspaceUser, Guid> workspaceUserWriteRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _currentUserService = currentUserService;
        _workspaceUserRepository = workspaceUserRepository;
        _workspaceUserWriteRepository = workspaceUserWriteRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(RemoveWorkspaceMemberCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;
        if (currentUserId is null) return Result.Failure(Error.Unauthorized());

        var requesterMembership = await _workspaceUserRepository.GetAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.UserId == currentUserId.Value,
            cancellationToken: cancellationToken);

        if (requesterMembership is null || 
           (requesterMembership.Role != WorkspaceRole.Owner && requesterMembership.Role != WorkspaceRole.Admin))
        {
            return Result.Failure(Error.Forbidden("You do not have permission to remove members."));
        }

        var targetMember = await _workspaceUserRepository.GetAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.UserId == request.MemberId,
            cancellationToken: cancellationToken);

        if (targetMember is null)
        {
            return Result.Failure(Error.NotFound("WorkspaceMember", "Member not found in this workspace."));
        }

        if (targetMember.Role == WorkspaceRole.Owner && requesterMembership.Role != WorkspaceRole.Owner)
        {
             return Result.Failure(Error.Forbidden("Admins cannot remove Owners.")); 
        }

        if (targetMember.Role == WorkspaceRole.Owner)
        {
            var ownerCount = await _workspaceUserRepository.CountAsync(
                x => x.WorkspaceId == request.WorkspaceId && x.Role == WorkspaceRole.Owner,
                cancellationToken);

            if (ownerCount <= 1)
            {
                return Result.Failure(Error.Conflict("Workspace.LastOwner", "Cannot remove the last owner. Transfer ownership first or delete the workspace."));
            }
        }

        _workspaceUserWriteRepository.Remove(targetMember);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"workspace_members_{request.WorkspaceId}_", cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"workspaces_user_{request.MemberId}_", cancellationToken);

        return Result.Success();
    }
}
using MediatR;
using Microsoft.AspNetCore.Identity;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities.Identity;
using RagChat.Domain.Entities.Workspace;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken;

namespace RagChat.Application.Features.Users.Commands.Remove;

public class RemoveUserCommandHandler : IRequestHandler<RemoveUserCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IReadRepository<RefreshTokenEntity, Guid> _refreshTokenReadRepository;
    private readonly IReadRepository<WorkspaceUser, Guid> _workspaceUserReadRepository;
    private readonly IWriteRepository<WorkspaceUser, Guid> _workspaceUserWriteRepository;
    
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public RemoveUserCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        IReadRepository<RefreshTokenEntity, Guid> refreshTokenReadRepository,
        IReadRepository<WorkspaceUser, Guid> workspaceUserReadRepository,
        IWriteRepository<WorkspaceUser, Guid> workspaceUserWriteRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _refreshTokenReadRepository = refreshTokenReadRepository;
        _workspaceUserReadRepository = workspaceUserReadRepository;
        _workspaceUserWriteRepository = workspaceUserWriteRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(RemoveUserCommand request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId == request.UserId)
        {
            return Result.Failure(Error.Conflict("Operation.NotAllowed", "You cannot delete your own account."));
        }

        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            return Result.Failure(Error.NotFound("User", request.UserId));
        }

        user.IsDeleted = true;
        user.IsActive = false;
        
        await _userManager.UpdateSecurityStampAsync(user);

        var activeTokens = await _refreshTokenReadRepository.GetAllAsync(
            rt => rt.UserId == user.Id && rt.Revoked == null,
            tracking: true,
            cancellationToken: cancellationToken);

        foreach (var token in activeTokens)
        {
            token.Revoked = DateTime.UtcNow;
            token.RevokedByIp = "System (User Deleted)";
            token.ReasonRevoked = "Account Deleted";
        }

        var userWorkspaces = await _workspaceUserReadRepository.GetAllAsync(
            wu => wu.UserId == user.Id,
            tracking: true,
            cancellationToken: cancellationToken);

        foreach (var workspaceUser in userWorkspaces)
        {
            workspaceUser.IsDeleted = true;
            _workspaceUserWriteRepository.Update(workspaceUser);

            await _cacheService.RemoveByPrefixAsync($"workspace_members_{workspaceUser.WorkspaceId}_", cancellationToken);
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result.Failure(Error.General("User.RemoveFailed", string.Join(" ", errors)));
        }
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
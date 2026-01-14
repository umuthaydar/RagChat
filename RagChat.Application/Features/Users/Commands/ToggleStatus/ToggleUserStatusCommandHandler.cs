using MediatR;
using Microsoft.AspNetCore.Identity;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities.Identity;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken;

namespace RagChat.Application.Features.Users.Commands.ToggleStatus;

public class ToggleUserStatusCommandHandler : IRequestHandler<ToggleUserStatusCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IReadRepository<RefreshTokenEntity, Guid> _refreshTokenReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ToggleUserStatusCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        IReadRepository<RefreshTokenEntity, Guid> refreshTokenReadRepository,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _refreshTokenReadRepository = refreshTokenReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(ToggleUserStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == _currentUserService.UserId && !request.IsActive)
        {
             return Result.Failure(Error.Conflict("Operation.NotAllowed", "You cannot deactivate your own account."));
        }

        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            return Result.Failure(Error.NotFound("User", request.UserId));
        }

        user.IsActive = request.IsActive;

        if (!user.IsActive)
        {
            await _userManager.UpdateSecurityStampAsync(user);

            var activeTokens = await _refreshTokenReadRepository.GetAllAsync(
                rt => rt.UserId == user.Id && rt.Revoked == null,
                tracking: true,
                cancellationToken: cancellationToken);

            foreach (var token in activeTokens)
            {
                token.Revoked = DateTime.UtcNow;
                token.RevokedByIp = "System (Admin Toggle)";
                token.ReasonRevoked = "User Deactivated by Admin";
            }
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result.Failure(Error.General("User.UpdateFailed", "Failed to update user status."));
        }
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
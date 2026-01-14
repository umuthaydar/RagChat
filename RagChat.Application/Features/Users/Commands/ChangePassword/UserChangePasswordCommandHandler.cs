using MediatR;
using Microsoft.AspNetCore.Identity;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities.Identity;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken;

namespace RagChat.Application.Features.Users.Commands.ChangePassword;

public class UserChangePasswordCommandHandler : IRequestHandler<UserChangePasswordCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IReadRepository<RefreshTokenEntity, Guid> _refreshTokenReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UserChangePasswordCommandHandler(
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

    public async Task<Result> Handle(UserChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return Result.Failure(Error.Unauthorized());

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
            return Result.Failure(Error.NotFound("User", userId.Value));

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(Error.General("User.PasswordChangeFailed", errors));
        }
        
        await _userManager.UpdateSecurityStampAsync(user);

        var activeTokens = await _refreshTokenReadRepository.GetAllAsync(
            rt => rt.UserId == user.Id && rt.Revoked == null, 
            tracking: true, 
            cancellationToken: cancellationToken);

        foreach (var token in activeTokens)
        {
            token.Revoked = DateTime.UtcNow;
            token.RevokedByIp = "System (Password Change)";
            token.ReasonRevoked = "Password Changed";
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
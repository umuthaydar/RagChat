using MediatR;
using Microsoft.AspNetCore.Identity;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities.Identity;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken;

namespace RagChat.Application.Features.Users.Commands.AssignRole;

public class AssignUserRoleCommandHandler : IRequestHandler<AssignUserRoleCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IWriteRepository<RefreshTokenEntity, Guid> _refreshTokenRepository;
    private readonly IReadRepository<RefreshTokenEntity, Guid> _refreshTokenReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssignUserRoleCommandHandler(
        UserManager<User> userManager, 
        RoleManager<Role> roleManager,
        IWriteRepository<RefreshTokenEntity, Guid> refreshTokenRepository,
        IReadRepository<RefreshTokenEntity, Guid> refreshTokenReadRepository,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenReadRepository = refreshTokenReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            return Result.Failure(new Error("User.NotFound", "User not found"));
        }

        var normalizedRoleName = request.RoleName.Trim();
        if (!await _roleManager.RoleExistsAsync(normalizedRoleName))
        {
            return Result.Failure(new Error("Role.NotFound", $"Role '{normalizedRoleName}' does not exist"));
        }

        if (await _userManager.IsInRoleAsync(user, normalizedRoleName))
        {
            return Result.Success(); 
        }

        var result = await _userManager.AddToRoleAsync(user, normalizedRoleName);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result.Failure(new Error("User.AssignRoleFailed", string.Join(" ", errors)));
        }

        await _userManager.UpdateSecurityStampAsync(user);

        var activeRefreshTokens = await _refreshTokenReadRepository.GetAllAsync(
            rt => rt.UserId == user.Id && rt.Revoked == null,
            tracking: true, 
            cancellationToken);

        foreach (var rt in activeRefreshTokens)
        {
            rt.Revoked = DateTime.UtcNow;
            rt.RevokedByIp = "System (Role Change)";
            rt.ReasonRevoked = $"Role changed to {normalizedRoleName}";
        }
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
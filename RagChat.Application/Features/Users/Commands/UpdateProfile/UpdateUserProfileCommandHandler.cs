using MediatR;
using Microsoft.AspNetCore.Identity;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities.Identity;

namespace RagChat.Application.Features.Users.Commands.UpdateProfile;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "PlatformUser", "Admin"
    };

    public UpdateUserProfileCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        bool isAdmin = _currentUserService.IsInRole("SystemAdmin") || _currentUserService.IsInRole("Admin");
        if (!isAdmin)
        {
            return Result.Failure(Error.Forbidden("Only administrators can update user profiles."));
        }

        var targetUser = await _userManager.FindByIdAsync(request.UserId);
        if (targetUser == null)
        {
            return Result.Failure(Error.NotFound("User", request.UserId));
        }

        targetUser.FirstName = request.FirstName.Trim();
        targetUser.LastName = request.LastName.Trim();

        if (!AllowedRoles.Contains(request.Role))
        {
            return Result.Failure(new Error("Role.Invalid", $"Invalid role: {request.Role}. Allowed: PlatfomUser, Admin"));
        }

        var validRoleName = AllowedRoles.First(r => r.Equals(request.Role, StringComparison.OrdinalIgnoreCase));

        var currentRoles = await _userManager.GetRolesAsync(targetUser);

        if (!currentRoles.Contains(validRoleName))
        {
            if (currentRoles.Any())
            {
                await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
            }

            var addResult = await _userManager.AddToRoleAsync(targetUser, validRoleName);
            if (!addResult.Succeeded)
            {
                return Result.Failure(Error.General("User.RoleUpdateFailed", "Failed to assign new role."));
            }

            await _userManager.UpdateSecurityStampAsync(targetUser);
        }

        var result = await _userManager.UpdateAsync(targetUser);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(Error.General("User.UpdateFailed", $"Update failed: {errors}"));
        }

        await _cacheService.RemoveByPrefixAsync($"user_profile_{targetUser.Id}_", cancellationToken);
        await _cacheService.RemoveByPrefixAsync($"workspaces_user_{targetUser.Id}_", cancellationToken);

        return Result.Success();
    }
}
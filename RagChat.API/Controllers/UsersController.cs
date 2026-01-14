using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RagChat.Application.Features.Users.Commands.ChangePassword;
using RagChat.Application.Features.Users.Commands.Create;
using RagChat.Application.Features.Users.Commands.UpdateProfile;
using RagChat.Application.Features.Users.Commands.AssignRole;
using RagChat.Application.Features.Users.Commands.ToggleStatus;
using RagChat.Application.Features.Users.Commands.Remove;
using RagChat.Application.Features.Users.Queries.GetCurrentUser;
using RagChat.Application.Features.Users.Queries.GetUserList;

namespace RagChat.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class UsersController : ApiControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetCurrentUserQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateUserProfileCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] UserChangePasswordCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{userId}/roles")]
    [Authorize(Roles = "SystemAdmin")] 
    public async Task<IActionResult> AssignRole(
        Guid userId, 
        [FromBody] AssignUserRoleCommand command, 
        CancellationToken cancellationToken)
    {
        var finalCommand = command with { UserId = userId };
        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{userId}/toggle-status")]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> ToggleStatus(
        Guid userId, 
        [FromBody] ToggleUserStatusCommand command, 
        CancellationToken cancellationToken)
    {
        var finalCommand = command with { UserId = userId };
        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{userId}")]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> RemoveUser(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new RemoveUserCommand(userId);
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> GetUserList(
        [FromQuery] GetUserListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(query, cancellationToken);
        return HandleResult(result);
    }
}
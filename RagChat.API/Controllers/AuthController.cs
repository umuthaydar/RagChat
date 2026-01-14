using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RagChat.Application.Features.Auth.Commands.Login;
using RagChat.Application.Features.Auth.Commands.RefreshToken;
using RagChat.Application.Features.Auth.Commands.ResetPassword;
using RagChat.Application.Features.Auth.Commands.RevokeRefreshToken;

namespace RagChat.API.Controllers;

[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var finalCommand = command with { IpAddress = GetIpAddress() };

        var result = await Sender.Send(finalCommand);
        return HandleResult(result);
    }


    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
    {
        var finalCommand = command with { IpAddress = GetIpAddress() };

        var result = await Sender.Send(finalCommand);
        return HandleResult(result);
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand request)
    {
        var command = new ResetPasswordCommand(request.Email, request.Token, request.NewPassword);
        
        var result = await Sender.Send(command);
        return HandleResult(result);
    }

    [HttpPost("revoke-token")]
    [Authorize]
    public async Task<IActionResult> Revoke([FromBody] RevokeRefreshTokenCommand command)
    {
        var finalCommand = command with { IpAddress = GetIpAddress() };
        
        var result = await Sender.Send(finalCommand);
        return HandleResult(result);
    }
}
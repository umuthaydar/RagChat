using Microsoft.AspNetCore.Mvc;
using MediatR;
using RagChat.Application.Common;

namespace RagChat.API.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<ISender>();
    private ISender? _sender;

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return HandleError(result.Error);
    }

    protected IActionResult HandleResult<T>(PaginatedResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return HandleError(result.Error);
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok();
        }
        return HandleError(result.Error);
    }

    private IActionResult HandleError(Error error)
    {
        if (error == Error.None)
        {
             return BadRequest("Operation failed with no explicit error.");
        }

        if (error.Code.EndsWith(".NotFound") || error.Code.Contains("NotFound"))
        {
            return NotFound(error);
        }

        if (error.Code == "Auth.Unauthorized")
        {
            return Unauthorized(error);
        }

        if (error.Code == "Auth.Forbidden")
        {
            return Forbid();
        }

        return BadRequest(error);
    }

    protected string GetIpAddress()
    {
        if (Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            var forwardedHeader = Request.Headers["X-Forwarded-For"].ToString();
            return forwardedHeader.Split(',')[0].Trim();
        }
        return HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "Unknown";
    }
}
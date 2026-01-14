using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RagChat.Application.Features.Notifications.Queries.GetList;
using RagChat.Application.Features.Notifications.Commands.MarkAsRead;
using RagChat.Application.Features.Notifications.Commands.MarkAllAsRead;

namespace RagChat.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class NotificationsController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] GetNotificationsQuery query, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var command = new MarkNotificationAsReadCommand(id);
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        var command = new MarkAllNotificationsAsReadCommand();
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
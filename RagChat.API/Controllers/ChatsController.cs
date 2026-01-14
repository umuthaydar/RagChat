using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RagChat.Application.Features.Chats.Commands.CreateSession;
using RagChat.Application.Features.Chats.Commands.SendMessage;
using RagChat.Application.Features.Chats.Queries.GetMessages;
using RagChat.Application.Features.Chats.Queries.GetList;
using RagChat.Application.Features.Chats.Commands.RenameSession;
using RagChat.Application.Features.Chats.Commands.DeleteSession;

namespace RagChat.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class ChatsController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateSession(
        [FromBody] CreateChatSessionCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{sessionId}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid sessionId, 
        [FromBody] SendChatMessageCommand command, 
        CancellationToken cancellationToken)
    {
        var finalCommand = command with { SessionId = sessionId };
        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("workspace/{workspaceId}")]
    public async Task<IActionResult> GetSessions(
        Guid workspaceId, 
        [FromQuery] GetWorkspaceSessionsQuery query,
        CancellationToken cancellationToken)
    {
        var finalQuery = query with { WorkspaceId = workspaceId };
        var result = await Sender.Send(finalQuery, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{sessionId}/messages")]
    public async Task<IActionResult> GetMessages(
        Guid sessionId, 
        [FromQuery] GetSessionMessagesQuery query,
        CancellationToken cancellationToken)
    {
        var finalQuery = query with { SessionId = sessionId };
        var result = await Sender.Send(finalQuery, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("{sessionId}/rename")]
    public async Task<IActionResult> RenameSession(
        Guid sessionId, 
        [FromBody] RenameChatSessionCommand command, 
        CancellationToken cancellationToken)
    {
        var finalCommand = command with { SessionId = sessionId };
        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{sessionId}")]
    public async Task<IActionResult> DeleteSession(
        Guid sessionId, 
        CancellationToken cancellationToken)
    {
        var command = new DeleteChatSessionCommand(sessionId);
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
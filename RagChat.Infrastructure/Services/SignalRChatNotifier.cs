using Microsoft.AspNetCore.SignalR;
using RagChat.Application.Interfaces;
using RagChat.Application.Models;
using RagChat.Domain.Entities;
using RagChat.Infrastructure.Hubs;

namespace RagChat.Infrastructure.Services;

public class SignalRChatNotifier : IChatNotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public SignalRChatNotifier(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendChunkAsync(Guid sessionId, string chunk, CancellationToken cancellationToken)
    {
        await _hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("ReceiveMessageChunk", chunk, cancellationToken);
    }

    public async Task SendCitationsAsync(Guid sessionId, IEnumerable<Citation> citations, CancellationToken cancellationToken)
    {
        var dtos = citations.Select(c => new 
        {
            documentId = c.DocumentId,
            documentTitle = c.DocumentTitle,
            pageNumber = c.PageNumber
        });

        await _hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("ReceiveCitations", dtos, cancellationToken);
    }

    public async Task SendStreamFinishedAsync(Guid sessionId, ChatMessageDto fullMessage, CancellationToken cancellationToken)
    {
        await _hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("ReceiveStreamFinished", fullMessage, cancellationToken);
    }
}
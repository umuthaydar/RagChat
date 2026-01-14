using RagChat.Application.Models;
using RagChat.Domain.Entities;

namespace RagChat.Application.Interfaces;

public interface IChatNotifier
{
    Task SendChunkAsync(Guid sessionId, string chunk, CancellationToken cancellationToken);
    Task SendCitationsAsync(Guid sessionId, IEnumerable<Citation> citations, CancellationToken cancellationToken);
    Task SendStreamFinishedAsync(Guid sessionId, ChatMessageDto fullMessage, CancellationToken cancellationToken);
}
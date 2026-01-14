using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Chats.Commands.CreateSession;

public record CreateChatSessionCommand(Guid WorkspaceId, string? Title) : IRequest<Result<Guid>>;
using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Chats.Commands.DeleteSession;

public record DeleteChatSessionCommand(Guid SessionId) : IRequest<Result>;
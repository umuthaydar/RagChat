using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Chats.Commands.SendMessage;

public record SendChatMessageCommand(Guid SessionId, string Message) : IRequest<Result<ChatMessageDto>>;
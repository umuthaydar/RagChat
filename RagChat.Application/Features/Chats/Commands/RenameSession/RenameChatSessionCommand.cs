using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Chats.Commands.RenameSession;

public record RenameChatSessionCommand(Guid SessionId, string NewTitle) : IRequest<Result>;
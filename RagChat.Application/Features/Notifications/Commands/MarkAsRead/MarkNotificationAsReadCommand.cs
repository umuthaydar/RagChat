using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Notifications.Commands.MarkAsRead;

public record MarkNotificationAsReadCommand(Guid Id) : IRequest<Result>;

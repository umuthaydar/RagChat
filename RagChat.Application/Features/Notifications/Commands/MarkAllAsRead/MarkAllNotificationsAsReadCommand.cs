using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Notifications.Commands.MarkAllAsRead;

public record MarkAllNotificationsAsReadCommand : IRequest<Result>;

using MassTransit;
using Microsoft.Extensions.Logging;
using RagChat.Application.Interfaces;
using RagChat.Application.Events;

namespace RagChat.Infrastructure.Messaging;

public class NotificationConsumer : IConsumer<DocumentProcessedEvent>
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<NotificationConsumer> _logger;

    public NotificationConsumer(
        INotificationService notificationService,
        ILogger<NotificationConsumer> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DocumentProcessedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation($"[Notification] Processing notification: User {message.UserId}");

        var type = message.IsSuccess ? Domain.Enums.NotificationType.Success : Domain.Enums.NotificationType.Error;
        var title = message.IsSuccess ? "Processing Successful" : "Error Occurred";
        var content = $"Your document '{message.DocumentTitle}' has been {(message.IsSuccess ? "processed successfully." : "failed to process.")}";
        
        await _notificationService.CreateAsync(
            message.UserId,
            title,
            content,
            type
        );
    }
}
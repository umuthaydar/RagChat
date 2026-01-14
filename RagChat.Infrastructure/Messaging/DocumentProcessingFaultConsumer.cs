using MassTransit;
using Microsoft.Extensions.Logging;
using RagChat.Application.Events;

namespace RagChat.Infrastructure.Messaging;

public class DocumentProcessingFaultConsumer : IConsumer<Fault<DocumentUploadedEvent>>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<DocumentProcessingFaultConsumer> _logger;

    public DocumentProcessingFaultConsumer(IPublishEndpoint publishEndpoint, ILogger<DocumentProcessingFaultConsumer> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<Fault<DocumentUploadedEvent>> context)
    {
        var originalMessage = context.Message.Message;
        var exceptions = context.Message.Exceptions;

        _logger.LogError("Document processing failed permanently after retries. DocumentId: {DocumentId}", originalMessage.DocumentId);

        await _publishEndpoint.Publish(new DocumentProcessedEvent
        {
            UserId = originalMessage.UserId,
            DocumentTitle = originalMessage.Title,
            IsSuccess = false,
            Timestamp = DateTime.UtcNow,
            ErrorMessage = exceptions.FirstOrDefault()?.Message ?? "Unknown error"
        });
    }
}
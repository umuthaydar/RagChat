using MassTransit;
using Microsoft.Extensions.Logging;
using RagChat.Application.Events;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Caching;

namespace RagChat.Infrastructure.Messaging;

public class DocumentProcessingConsumer : IConsumer<DocumentUploadedEvent>
{
    private readonly IDocumentProcessor _documentProcessor;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ICacheService _cacheService;
    private readonly ILogger<DocumentProcessingConsumer> _logger;

    public DocumentProcessingConsumer(
        IDocumentProcessor documentProcessor,
        IPublishEndpoint publishEndpoint,
        ICacheService cacheService,
        ILogger<DocumentProcessingConsumer> logger)
    {
        _documentProcessor = documentProcessor;
        _publishEndpoint = publishEndpoint;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DocumentUploadedEvent> context)
    {
        var documentId = context.Message.DocumentId;
        var workspaceId = context.Message.WorkspaceId;

        _logger.LogInformation("Document processing started...");

        try
        {
            bool isSuccess = await _documentProcessor.ProcessDocumentAsync(documentId);

            if (isSuccess)
            {
                _logger.LogInformation("Processing successful.");

                await _cacheService.RemoveByPrefixAsync($"documents_workspace_{workspaceId}_", context.CancellationToken);
            }
            else
            {
                _logger.LogWarning("Processing failed explicitly.");
            }

            await _publishEndpoint.Publish(new DocumentProcessedEvent
            {
                UserId = context.Message.UserId,
                DocumentTitle = context.Message.Title,
                IsSuccess = isSuccess,
                Timestamp = DateTime.UtcNow
            });

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error...");
            throw;
        }
    }
}
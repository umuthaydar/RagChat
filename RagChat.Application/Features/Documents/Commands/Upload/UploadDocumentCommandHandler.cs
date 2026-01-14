using MassTransit;
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Events;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Storage;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.Documents.Commands.Upload;

public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Result<Guid>>
{
    private readonly IWriteRepository<Document, Guid> _writeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;
    private readonly ICacheService _cacheService;

    public UploadDocumentCommandHandler(
        IWriteRepository<Document, Guid> writeRepository,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorageService,
        ICacheService cacheService)
    {
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
        _currentUserService = currentUserService;
        _fileStorageService = fileStorageService;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
{
    var userId = _currentUserService.UserId;
    if (userId is null) 
        return Result<Guid>.Failure(Error.Unauthorized());

    string savedFilePath;
    try
    {
        savedFilePath = await _fileStorageService.UploadAsync(request.File, request.WorkspaceId, cancellationToken);
    }
    catch (Exception ex)
    {
        return Result<Guid>.Failure(Error.General("File.UploadFailed", $"File could not be saved: {ex.Message}"));
    }

    var docType = GetDocumentType(request.File.FileName);

    var document = new Document
    {
        WorkspaceId = request.WorkspaceId,
        Title = request.File.FileName,
        FileName = Path.GetFileName(savedFilePath),
        StoragePath = savedFilePath,
        FileSize = request.File.Length,
        DocumentType = docType,
        Status = DocumentStatus.Pending,
        CreatedBy = userId.Value,
        CreatedAt = DateTime.UtcNow
    };

    try
    {
        await _writeRepository.AddAsync(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
    catch (Exception ex)
    {
        await _fileStorageService.DeleteAsync(savedFilePath, cancellationToken); 
        
        return Result<Guid>.Failure(Error.General("Document.SaveFailed", $"Database error: {ex.Message}"));
    }

    try
    {
        await _cacheService.RemoveByPrefixAsync($"documents_workspace_{request.WorkspaceId}_", cancellationToken);

        await _publishEndpoint.Publish(new DocumentUploadedEvent
        {
            DocumentId = document.Id,
            UserId = userId.Value,
            Title = document.Title,
            WorkspaceId = request.WorkspaceId
        }, cancellationToken);
    }
    catch (Exception ex)
    {
        document.Status = DocumentStatus.Failed;
        document.ErrorMessage = $"Uploaded but failed to queue for processing: {ex.Message}";
        
        _writeRepository.Update(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Failure(Error.General("Event.PublishFailed", "Document saved but processing could not start."));
    }

    return Result<Guid>.Success(document.Id);
}

    private static DocumentType GetDocumentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".pdf" => DocumentType.Pdf,
            ".doc" or ".docx" => DocumentType.Word,
            ".xls" or ".xlsx" => DocumentType.Excel,
            ".txt" => DocumentType.Text,
            ".md" => DocumentType.Markdown,
            ".html" or ".htm" => DocumentType.Html,
            ".json" => DocumentType.Json,
            _ => DocumentType.Unknown
        };
    }
}
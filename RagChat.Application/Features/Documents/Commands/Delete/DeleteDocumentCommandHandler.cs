using MediatR;
using Microsoft.Extensions.Logging;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Storage;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Documents.Commands.Delete;

public class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, Result>
{
    private readonly IWriteRepository<Document, Guid> _writeRepository;
    private readonly IReadRepository<Document, Guid> _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteDocumentCommandHandler> _logger;
    private readonly IFileStorageService _fileStorageService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public DeleteDocumentCommandHandler(
        IWriteRepository<Document, Guid> writeRepository,
        IReadRepository<Document, Guid> readRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteDocumentCommandHandler> logger,
        IFileStorageService fileStorageService,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _fileStorageService = fileStorageService;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await _readRepository.GetByIdAsync(request.Id, tracking: true, cancellationToken);

        if (document == null)
        {
            return Result.Failure(Error.NotFound("Document", request.Id));
        }

        var userId = _currentUserService.UserId;
        
        if (userId == null) 
             return Result.Failure(Error.Unauthorized());
        
        var isAdmin = _currentUserService.IsInRole("SystemAdmin");

        if (!isAdmin)
        {
            return Result.Failure(Error.Forbidden("You do not have permission to delete this document."));
        }

        try
        {
            if (!string.IsNullOrEmpty(document.StoragePath))
            {
                await _fileStorageService.DeleteAsync(document.StoragePath, cancellationToken);
                _logger.LogInformation("Deleted physical file for document {DocumentId}", document.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete physical file: {Path}. Continuing with DB deletion.", document.StoragePath);
        }

        var workspaceId = document.WorkspaceId;

        _writeRepository.Remove(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"documents_workspace_{workspaceId}_", cancellationToken);

        return Result.Success();
    }
}
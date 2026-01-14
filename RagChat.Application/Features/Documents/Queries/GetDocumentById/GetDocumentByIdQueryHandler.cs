using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Documents.Queries.GetDocumentById;

public class GetDocumentByIdQueryHandler : IRequestHandler<GetDocumentByIdQuery, Result<DocumentDetailDto>>
{
    private readonly IReadRepository<Document, Guid> _readRepository;

    public GetDocumentByIdQueryHandler(IReadRepository<Document, Guid> readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<Result<DocumentDetailDto>> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
    {

        var documentDto = await _readRepository.Query()
            .Where(x => x.Id == request.Id)
            .Select(x => new DocumentDetailDto(
                x.Id,
                x.Title,
                x.FileName,
                x.FileSize,
                x.DocumentType,
                x.Status,
                x.Chunks.Count,
                x.CreatedAt,
                x.ErrorMessage
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (documentDto == null)
        {
            return Result<DocumentDetailDto>.Failure(Error.NotFound("Document", request.Id));
        }

        return Result<DocumentDetailDto>.Success(documentDto);
    }
}

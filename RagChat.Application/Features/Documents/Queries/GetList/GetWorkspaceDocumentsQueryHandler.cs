using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Documents.Queries.GetList;

public class GetWorkspaceDocumentsQueryHandler : IRequestHandler<GetWorkspaceDocumentsQuery, PaginatedResult<DocumentDto>>
{
    private readonly IReadRepository<Document, Guid> _readRepository;
    private readonly IMapper _mapper;

    public GetWorkspaceDocumentsQueryHandler(
        IReadRepository<Document, Guid> readRepository, 
        IMapper mapper)
    {
        _readRepository = readRepository;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<DocumentDto>> Handle(GetWorkspaceDocumentsQuery request, CancellationToken cancellationToken)
    {
        var query = _readRepository.Query()
            .Where(d => d.WorkspaceId == request.WorkspaceId);

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var search = request.SearchText.ToLower();
            query = query.Where(d => d.Title.ToLower().Contains(search));
        }

        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            query = query.OrderByDescending(d => d.CreatedAt);
        }
        else
        {
            query = request.SortBy.ToLower() switch
            {
                "title" => request.SortDescending ? query.OrderByDescending(d => d.Title) : query.OrderBy(d => d.Title),
                "filesize" => request.SortDescending ? query.OrderByDescending(d => d.FileSize) : query.OrderBy(d => d.FileSize),
                "createdat" => request.SortDescending ? query.OrderByDescending(d => d.CreatedAt) : query.OrderBy(d => d.CreatedAt),
                _ => query.OrderByDescending(d => d.CreatedAt)
            };
        }

        var dtoQuery = query.ProjectTo<DocumentDto>(_mapper.ConfigurationProvider);

        return await PaginatedResult<DocumentDto>.CreateAsync(
            dtoQuery, 
            request.PageNumber, 
            request.PageSize,
            cancellationToken);
    }
}

using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Chats.Queries.GetList;

public class GetWorkspaceSessionsQueryHandler : IRequestHandler<GetWorkspaceSessionsQuery, PaginatedResult<ChatSessionDto>>
{
    private readonly IReadRepository<ChatSession, Guid> _readRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetWorkspaceSessionsQueryHandler(
        IReadRepository<ChatSession, Guid> readRepository, 
        IMapper mapper,
        ICurrentUserService currentUserService
        )
    {
        _readRepository = readRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResult<ChatSessionDto>> Handle(GetWorkspaceSessionsQuery request, CancellationToken cancellationToken)
    {

        var userId = _currentUserService.UserId;

        var query = _readRepository.Query()
            .Where(s => s.WorkspaceId == request.WorkspaceId && s.UserId == userId);

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var search = request.SearchText.ToLower();
            query = query.Where(s => s.Title.ToLower().Contains(search));
        }

        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            query = query.OrderByDescending(s => s.CreatedAt);
        }
        else
        {
            query = request.SortBy.ToLower() switch
            {
                "title" => request.SortDescending ? query.OrderByDescending(s => s.Title) : query.OrderBy(s => s.Title),
                "createdat" => request.SortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
                _ => query.OrderByDescending(s => s.CreatedAt)
            };
        }
        
        var dtoQuery = query.ProjectTo<ChatSessionDto>(_mapper.ConfigurationProvider);

        return await PaginatedResult<ChatSessionDto>.CreateAsync(
            dtoQuery, 
            request.PageNumber, 
            request.PageSize,
            cancellationToken);
    }
}
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Chats.Queries.GetMessages;

public class GetSessionMessagesQueryHandler : IRequestHandler<GetSessionMessagesQuery, PaginatedResult<ChatMessageDto>>
{
    private readonly IReadRepository<ChatSession, Guid> _sessionRepository;
    private readonly IReadRepository<ChatMessage, Guid> _messageRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetSessionMessagesQueryHandler(
        IReadRepository<ChatSession, Guid> sessionRepository,
        IReadRepository<ChatMessage, Guid> messageRepository,
        IMapper mapper,
        ICurrentUserService currentUserService
        )
    {
        _sessionRepository = sessionRepository;
        _messageRepository = messageRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResult<ChatMessageDto>> Handle(GetSessionMessagesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var session = await _sessionRepository.GetByIdAsync(request.SessionId, tracking: false, cancellationToken);

        if (session == null)
        {
            return PaginatedResult<ChatMessageDto>.Failure(Error.NotFound("ChatSession", request.SessionId));
        }

        if (session.UserId != userId)
        {
            return PaginatedResult<ChatMessageDto>.Failure(Error.Forbidden("You do not own this session."));
        }

        var query = _messageRepository.Query()
            .AsNoTracking()
            .Where(m => m.ChatSessionId == request.SessionId)
            .OrderBy(m => m.CreatedAt);

        var dtoQuery = query.ProjectTo<ChatMessageDto>(_mapper.ConfigurationProvider);

        return await PaginatedResult<ChatMessageDto>.CreateAsync(
            dtoQuery, 
            request.PageNumber, 
            request.PageSize,
            cancellationToken);
    }
}

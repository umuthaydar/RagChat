using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Chats.Commands.CreateSession;

public class CreateChatSessionCommandHandler : IRequestHandler<CreateChatSessionCommand, Result<Guid>>
{
    private readonly IWriteRepository<ChatSession, Guid> _writeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public CreateChatSessionCommandHandler(
        IWriteRepository<ChatSession, Guid> writeRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateChatSessionCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return Result<Guid>.Failure(Error.Unauthorized());

        var session = new ChatSession
        {
            WorkspaceId = request.WorkspaceId,
            Title = request.Title ?? "New Chat",
            UserId = userId.Value,
            CreatedAt = DateTime.UtcNow
        };

        await _writeRepository.AddAsync(session);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"chat_sessions_{request.WorkspaceId}_", cancellationToken);

        return Result<Guid>.Success(session.Id);
    }
}

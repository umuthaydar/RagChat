using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Chats.Commands.DeleteSession;

public class DeleteChatSessionCommandHandler : IRequestHandler<DeleteChatSessionCommand, Result>
{
    private readonly IReadRepository<ChatSession, Guid> _readRepository;
    private readonly IWriteRepository<ChatSession, Guid> _writeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public DeleteChatSessionCommandHandler(
        IReadRepository<ChatSession, Guid> readRepository, 
        IWriteRepository<ChatSession, Guid> writeRepository, 
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _readRepository = readRepository;
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(DeleteChatSessionCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return Result.Failure(Error.Unauthorized());
        }

        var session = await _readRepository.GetByIdAsync(request.SessionId, tracking: false, cancellationToken);
        if (session == null)
        {
            return Result.Failure(Error.NotFound("ChatSession", request.SessionId));
        }

        if (session.UserId != userId.Value)
        {
            return Result.Failure(Error.Forbidden("You are not authorized to delete this session."));
        }

        _writeRepository.Remove(session);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"chat_sessions_{session.WorkspaceId}_", cancellationToken);

        return Result.Success();
    }
}
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Chats.Commands.RenameSession;

public class RenameChatSessionCommandHandler : IRequestHandler<RenameChatSessionCommand, Result>
{
    private readonly IReadRepository<ChatSession, Guid> _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public RenameChatSessionCommandHandler(
        IReadRepository<ChatSession, Guid> readRepository, 
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(RenameChatSessionCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return Result.Failure(Error.Unauthorized());
        }

        var session = await _readRepository.GetByIdAsync(request.SessionId, tracking: true, cancellationToken);

        if (session == null)
        {
            return Result.Failure(Error.NotFound("ChatSession", request.SessionId));
        }

        if (session.UserId != userId.Value)
        {
            return Result.Failure(Error.Forbidden("You are not authorized to rename this session."));
        }

        session.Title = request.NewTitle;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"chat_sessions_{session.WorkspaceId}_", cancellationToken);

        return Result.Success();
    }
}

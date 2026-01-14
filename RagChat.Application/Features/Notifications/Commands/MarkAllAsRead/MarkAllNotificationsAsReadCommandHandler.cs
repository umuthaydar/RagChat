using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Notifications.Commands.MarkAllAsRead;

public class MarkAllNotificationsAsReadCommandHandler : IRequestHandler<MarkAllNotificationsAsReadCommand, Result>
{
    private readonly IReadRepository<Notification, Guid> _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public MarkAllNotificationsAsReadCommandHandler(
        IReadRepository<Notification, Guid> readRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return Result.Failure(Error.Unauthorized());
        }

        var unreadNotifications = await _readRepository.GetAllAsync(
            x => x.UserId == userId && !x.IsRead,
            tracking: true, 
            cancellationToken: cancellationToken);

        if (unreadNotifications.Count == 0)
        {
            return Result.Success();
        }

        foreach (var notification in unreadNotifications)
        {
            notification.IsRead = true;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

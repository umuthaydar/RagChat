using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Notifications.Commands.MarkAsRead;

public class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, Result>
{
    private readonly IReadRepository<Notification, Guid> _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public MarkNotificationAsReadCommandHandler(
        IReadRepository<Notification, Guid> readRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return Result.Failure(Error.Unauthorized());
        }

        var notification = await _readRepository.GetByIdAsync(request.Id, tracking: true, cancellationToken: cancellationToken);

        if (notification == null)
        {
            return Result.Failure(Error.NotFound("Notification", request.Id));
        }

        if (notification.UserId != userId.Value)
        {
            return Result.Failure(Error.Forbidden("You do not have permission to access this notification."));
        }

        if (notification.IsRead)
        {
            return Result.Success();
        }

        notification.IsRead = true;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
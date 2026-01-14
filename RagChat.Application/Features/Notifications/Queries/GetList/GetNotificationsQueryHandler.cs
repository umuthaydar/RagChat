using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities;

namespace RagChat.Application.Features.Notifications.Queries.GetList;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, PaginatedResult<NotificationDto>>
{
    private readonly IReadRepository<Notification, Guid> _readRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetNotificationsQueryHandler(
        IReadRepository<Notification, Guid> readRepository,
        ICurrentUserService currentUserService)
    {
        _readRepository = readRepository;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResult<NotificationDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return PaginatedResult<NotificationDto>.Failure(Error.Unauthorized());
        }

        var query = _readRepository.Query()
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (request.UnreadOnly)
        {
            query = query.Where(x => !x.IsRead);
        }

        query = query.OrderByDescending(x => x.CreatedAt);

        var dtoQuery = query.Select(x => new NotificationDto(
            x.Id,
            x.Title,
            x.Message,
            x.Type.ToString(),
            x.IsRead,
            x.CreatedAt
        ));

        return await PaginatedResult<NotificationDto>.CreateAsync(
            dtoQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}

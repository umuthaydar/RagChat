using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities;
using RagChat.Domain.Enums;
using RagChat.Infrastructure.Hubs;

namespace RagChat.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IWriteRepository<Notification, Guid> _writeRepository;
    private readonly IReadRepository<Notification, Guid> _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(
        IWriteRepository<Notification, Guid> writeRepository,
        IReadRepository<Notification, Guid> readRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IHubContext<NotificationHub> hubContext)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _hubContext = hubContext;
    }

    public async Task<Result<Guid>> CreateAsync(Guid userId, string title, string message, NotificationType type, Guid? relatedEntityId = null)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            RelatedEntityId = relatedEntityId,
            CreatedAt = DateTime.UtcNow
        };

        await _writeRepository.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();

        var notificationDto = _mapper.Map<NotificationDto>(notification);
        
        await _hubContext.Clients.Group(userId.ToString())
            .SendAsync("ReceiveNotification", notificationDto);

        return Result<Guid>.Success(notification.Id);
    }


}

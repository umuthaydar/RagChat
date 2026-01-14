using RagChat.Application.Common;
using RagChat.Application.Models;
using RagChat.Domain.Enums;

namespace RagChat.Application.Interfaces;

public interface INotificationService
{
    Task<Result<Guid>> CreateAsync(Guid userId, string title, string message, NotificationType type, Guid? relatedEntityId = null);

}

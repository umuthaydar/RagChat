using RagChat.Domain.Enums;

namespace RagChat.Application.Models;

public record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    string Type, 
    bool IsRead,
    DateTimeOffset CreatedAt
);

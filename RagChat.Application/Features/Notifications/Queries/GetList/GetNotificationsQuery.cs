using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Notifications.Queries.GetList;

public record GetNotificationsQuery : PaginationParams, IRequest<PaginatedResult<NotificationDto>>, ICacheable
{
    public bool UnreadOnly { get; set; }

    [JsonIgnore]
    [BindNever]
    public string CacheKey => $"notifications_p{PageNumber}_s{PageSize}_unread_{UnreadOnly}";

    [JsonIgnore]
    [BindNever]
    public TimeSpan? Expiration => TimeSpan.FromMinutes(1);
}
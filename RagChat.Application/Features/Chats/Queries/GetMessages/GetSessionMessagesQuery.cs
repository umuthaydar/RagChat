using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Chats.Queries.GetMessages;

public record GetSessionMessagesQuery : PaginationParams, IRequest<PaginatedResult<ChatMessageDto>>, ICacheable
{
    public Guid SessionId { get; set; }

    [JsonIgnore]
    [BindNever]
    public string CacheKey => $"session_messages_{SessionId}_p{PageNumber}_s{PageSize}";

    [JsonIgnore]
    [BindNever]
    public TimeSpan? Expiration => TimeSpan.FromSeconds(30); 
}
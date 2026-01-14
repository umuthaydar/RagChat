using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Workspaces.Queries.GetList;

public record GetUserWorkspacesQuery : PaginationParams, IRequest<PaginatedResult<WorkspaceDto>>, ICacheable
{
    public Guid? UserId { get; set; }

    [JsonIgnore]
    [BindNever] 
    public string CacheKey => $"workspaces_user_{UserId}_p{PageNumber}_s{PageSize}_{SearchText}_{SortBy}_{SortDescending}";

    [JsonIgnore]
    [BindNever]
    public TimeSpan? Expiration => TimeSpan.FromMinutes(5);
}
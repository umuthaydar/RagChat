using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.WorkspaceMembers.Queries.GetList;

public record GetWorkspaceMembersQuery : PaginationParams, IRequest<PaginatedResult<WorkspaceMemberDto>>, ICacheable
{
    public Guid WorkspaceId { get; set; }

    [JsonIgnore]
    [BindNever]
    public string CacheKey => $"workspace_members_{WorkspaceId}_p{PageNumber}_s{PageSize}_{SearchText}_{SortBy}_{SortDescending}";

    [JsonIgnore]
    [BindNever]
    public TimeSpan? Expiration => TimeSpan.FromMinutes(5);
}
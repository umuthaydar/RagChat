using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Documents.Queries.GetList;

public record GetWorkspaceDocumentsQuery : PaginationParams, IRequest<PaginatedResult<DocumentDto>>, ICacheable
{
    public Guid WorkspaceId { get; set; }

    [JsonIgnore]
    [BindNever]
    public string CacheKey => $"documents_workspace_{WorkspaceId}_p{PageNumber}_s{PageSize}_{SearchText}_{SortBy}_{SortDescending}";

    [JsonIgnore]
    [BindNever]
    public TimeSpan? Expiration => TimeSpan.FromMinutes(5);
}
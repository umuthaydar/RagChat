using System.Text.Json.Serialization;
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Workspaces.Queries.GetById;

public record GetWorkspaceByIdQuery(Guid Id) : IRequest<Result<WorkspaceDto>>, ICacheable
{
    [JsonIgnore]
    public string CacheKey => $"workspace_detail_{Id}";
    
    [JsonIgnore]
    public TimeSpan? Expiration => TimeSpan.FromMinutes(30);
}
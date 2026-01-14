using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Documents.Queries.GetDocumentById;

public record GetDocumentByIdQuery(Guid Id) : IRequest<Result<DocumentDetailDto>>, ICacheable
{
    [JsonIgnore]
    [BindNever]
    public string CacheKey => $"document-detail-{Id}";

    [JsonIgnore]
    [BindNever]
    public TimeSpan? Expiration => TimeSpan.FromMinutes(30); 
}
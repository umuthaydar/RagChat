using RagChat.Application.Common;

namespace RagChat.Application.Extensions;

public static class QueryableExtensions
{
    public static Task<PaginatedResult<T>> ToPaginatedListAsync<T>(this IQueryable<T> queryable, int pageNumber, int pageSize)
        => PaginatedResult<T>.CreateAsync(queryable, pageNumber, pageSize);
}

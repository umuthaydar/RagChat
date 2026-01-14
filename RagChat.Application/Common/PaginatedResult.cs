using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace RagChat.Application.Common;

public class PaginatedResult<T> : Result
{
    public List<T> Items { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    [JsonConstructor]
    public PaginatedResult() : base(true, Error.None)
    {
        Items = new List<T>();
    }

    internal PaginatedResult(List<T> items, int count, int pageNumber, int pageSize) 
        : base(true, Error.None)
    {
        Items = items;
        TotalCount = count;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
    }
    
    private PaginatedResult(Error error) : base(false, error)
    {
        Items = new List<T>();
    }

    public static PaginatedResult<T> Success(List<T> items, int count, int pageNumber, int pageSize)
        => new(items, count, pageNumber, pageSize);

    public static new PaginatedResult<T> Failure(Error error)
        => new(error);

    public static async Task<PaginatedResult<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var count = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedResult<T>(items, count, pageNumber, pageSize);
    }
}
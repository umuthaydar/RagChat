namespace RagChat.Application.Common;

public record PaginationParams
{
    private const int MaxPageSize = 50;
    private const int DefaultPageSize = 10;
    
    private int _pageNumber = 1;
    private int _pageSize = DefaultPageSize;

    public int PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? DefaultPageSize : value);
    }

    public string? SearchText { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }

    public int Skip => (PageNumber - 1) * PageSize;
    public int Take => PageSize;
}

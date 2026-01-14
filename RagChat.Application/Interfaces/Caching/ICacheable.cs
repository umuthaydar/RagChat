namespace RagChat.Application.Interfaces.Caching;

public interface ICacheable
{
    string CacheKey { get; }
    TimeSpan? Expiration { get; }
}
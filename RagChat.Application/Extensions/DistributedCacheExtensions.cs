using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace RagChat.Application.Extensions;

public static class DistributedCacheExtensions
{
    public static async Task SetAsync<T>(
        this IDistributedCache cache, 
        string key, 
        T value, 
        TimeSpan? absoluteExpireTime = null, 
        CancellationToken cancellationToken = default)
    {
        var options = new DistributedCacheEntryOptions();
        
        if (absoluteExpireTime.HasValue)
            options.AbsoluteExpirationRelativeToNow = absoluteExpireTime;

        var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
        
        await cache.SetAsync(key, bytes, options, cancellationToken);
    }

    public static async Task<T?> GetAsync<T>(
        this IDistributedCache cache, 
        string key, 
        CancellationToken cancellationToken = default)
    {
        var bytes = await cache.GetAsync(key, cancellationToken);
        
        if (bytes == null) 
            return default;

        return JsonSerializer.Deserialize<T>(bytes);
    }
}

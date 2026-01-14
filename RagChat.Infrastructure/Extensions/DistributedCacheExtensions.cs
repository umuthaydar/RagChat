using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace RagChat.Infrastructure.Extensions;

public static class DistributedCacheExtensions
{
    public static async Task SetAsync<T>(this IDistributedCache cache, string key, T value, TimeSpan? absoluteExpireTime = null)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpireTime ?? TimeSpan.FromMinutes(60)
        };

        var json = JsonSerializer.Serialize(value);
        await cache.SetStringAsync(key, json, options);
    }

    public static async Task<T?> GetAsync<T>(this IDistributedCache cache, string key)
    {
        var json = await cache.GetStringAsync(key);
        if (json == null) return default;

        return JsonSerializer.Deserialize<T>(json);
    }
}
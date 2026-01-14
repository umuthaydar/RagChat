using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using RagChat.Application.Extensions;
using RagChat.Application.Interfaces.Caching;

namespace RagChat.Infrastructure.Services.Caching;

public class CacheService : ICacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    
    private const string _instanceName = "RagChat_";

    public CacheService(IDistributedCache distributedCache, IConnectionMultiplexer connectionMultiplexer)
    {
        _distributedCache = distributedCache;
        _connectionMultiplexer = connectionMultiplexer;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        return await _distributedCache.GetAsync<T>(key, cancellationToken);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        await _distributedCache.SetAsync(key, value, expiration, cancellationToken);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _distributedCache.RemoveAsync(key, cancellationToken);
    }

    public async Task RemoveByPrefixAsync(string prefixKey, CancellationToken cancellationToken = default)
    {
        var server = _connectionMultiplexer.GetServer(_connectionMultiplexer.GetEndPoints().First());
        
        var fullPattern = $"{_instanceName}{prefixKey}*";

        var keys = server.Keys(pattern: fullPattern);
        
        var db = _connectionMultiplexer.GetDatabase();
        
        foreach (var key in keys)
        {
            await db.KeyDeleteAsync(key);
        }
    }
}
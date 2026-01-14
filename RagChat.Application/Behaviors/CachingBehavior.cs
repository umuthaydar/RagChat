using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using RagChat.Application.Common; 
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Caching; 
using System.Text;
using System.Text.Json;

namespace RagChat.Application.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheable
    where TResponse : Result 
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;
    private readonly ICurrentUserService _currentUserService;

    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public CachingBehavior(
        IDistributedCache cache, 
        ILogger<CachingBehavior<TRequest, TResponse>> logger,
        ICurrentUserService currentUserService)
    {
        _cache = cache;
        _logger = logger;
        _currentUserService = currentUserService;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        SetUserIdIfExists(request);

        var cacheKey = request.CacheKey;
        
        var cachedData = await _cache.GetAsync(cacheKey, cancellationToken);
        if (cachedData != null)
        {
            var cachedString = Encoding.UTF8.GetString(cachedData);
            var deserialized = JsonSerializer.Deserialize<TResponse>(cachedString, _serializerOptions);
            
            if (deserialized != null)
            {
                _logger.LogInformation("Fetched from Cache: {CacheKey}", cacheKey);
                return deserialized;
            }
        }

        return await GetResponseAndAddToCache();

        async Task<TResponse> GetResponseAndAddToCache()
        {
            var response = await next();

            if (response != null && response.IsSuccess)
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = request.Expiration ?? TimeSpan.FromMinutes(30)
                };

                var serializedData = JsonSerializer.Serialize(response, _serializerOptions);
                var dataBytes = Encoding.UTF8.GetBytes(serializedData);

                await _cache.SetAsync(cacheKey, dataBytes, options, cancellationToken);
                
                _logger.LogInformation("Added to Cache: {CacheKey}", cacheKey);
            }

            return response!;
        }
    }

    private void SetUserIdIfExists(TRequest request)
    {
        var userIdProperty = request.GetType().GetProperty("UserId");

        if (userIdProperty != null && userIdProperty.CanWrite)
        {
            var currentValue = userIdProperty.GetValue(request);
            if (currentValue == null)
            {
                var currentUserId = _currentUserService.UserId;
                if (currentUserId != null)
                {
                    userIdProperty.SetValue(request, currentUserId);
                }
            }
        }
    }
}
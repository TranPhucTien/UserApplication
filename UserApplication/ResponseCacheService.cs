using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace UserApplication;

public class ResponseCacheService : IResponseCacheService
{
    private readonly IDistributedCache _distributedCache;

    public ResponseCacheService(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public async Task SetCachedResponseAsync(string cacheKey, object? response, TimeSpan timeToLive)
    {
        if (response == null)
            return;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var responseJson = JsonSerializer.Serialize(response, options);

        await _distributedCache.SetStringAsync(cacheKey, responseJson, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = timeToLive
        });
    }

    public async Task<string?> GetCachedResponseAsync(string cacheKey)
    {
        var cacheResponse = await _distributedCache.GetStringAsync(cacheKey);

        return string.IsNullOrEmpty(cacheResponse) ? null : cacheResponse;
    }
}
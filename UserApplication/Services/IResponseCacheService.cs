namespace UserApplication;

public interface IResponseCacheService
{
    Task SetCachedResponseAsync(string cacheKey, object? response, TimeSpan timeToLive);

    Task<string?> GetCachedResponseAsync(string cacheKey);
}
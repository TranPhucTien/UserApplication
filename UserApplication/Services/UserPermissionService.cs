using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using UserApplication.Controllers;

namespace UserApplication.Services;

public class UserPermissionService : IUserPermissionService
{
    private readonly IDistributedCache _cache;

    public UserPermissionService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<bool> IsPermissionUpdated(string userId)
    {
        var cachekey = $"updateRole_user_{userId}";
        var cachedResponse = await _cache.GetStringAsync(cachekey);

        return string.IsNullOrEmpty(cachedResponse) == false;
    }
}
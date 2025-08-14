using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace UserApplication.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UserController : Controller
{
    private readonly IDistributedCache _cache;

    public UserController(IDistributedCache cache)
    {
        _cache = cache;
    }

    [HttpGet("me")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = User.FindFirst(ClaimTypes.Name)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var firstName = User.FindFirst("firstName")?.Value;
        var lastName = User.FindFirst("lastName")?.Value;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            return BadRequest("Invalid user ID format");
        }
        
        var cachekey = $"updateRole_user_{parsedUserId}";
        var cachedResponse = await _cache.GetStringAsync(cachekey);
        
        if (!string.IsNullOrEmpty(cachedResponse))
        {
            RoleUpdateCache cacheObj;
            try
            {
                cacheObj = System.Text.Json.JsonSerializer.Deserialize<RoleUpdateCache>(cachedResponse);
            }
            catch
            {
                cacheObj = null;
            }

            if (cacheObj != null)
            {
                var updatedTime = cacheObj.UpdatedTime;

                var tokenCreatedStr = User.FindFirst("iat")?.Value;
                if (long.TryParse(tokenCreatedStr, out var tokenCreatedUnix))
                {
                    var tokenCreatedTime = DateTimeOffset.FromUnixTimeSeconds(tokenCreatedUnix).UtcDateTime;

                    if (tokenCreatedTime < updatedTime)
                    {
                        return Unauthorized("Your token is outdated due to a role update. Please re-authenticate.");
                    }
                }
            }
        }

        var user = new
        {
            Id = parsedUserId,
            Email = email,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            Roles = roles
        };

        return Ok(user);
    }
}

public class RoleUpdateCache
{
    
    public DateTime UpdatedTime { get; set; }
}
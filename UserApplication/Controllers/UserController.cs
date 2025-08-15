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
    [Authorize]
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
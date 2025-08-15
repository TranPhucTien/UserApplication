using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using UserApplication.Requirement;
using UserApplication.Services;

namespace UserApplication.Handler;

public class CheckUpdatedPermissionHandler : AuthorizationHandler<CheckUpdatedPermissionRequirement>
{
    private readonly IUserPermissionService _userPermissionService;

    public CheckUpdatedPermissionHandler(IUserPermissionService userService)
    {
        _userPermissionService = userService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CheckUpdatedPermissionRequirement requirement)
    {
        var user = context.User;
        if (user.Identity != null && !user.Identity.IsAuthenticated)
        {
            context.Fail();
            return;
        }

        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
        {
            context.Fail();
            return;
        }

        var isPermissionUpdated = await _userPermissionService.IsPermissionUpdated(userId);

        if (isPermissionUpdated)
        {
            context.Fail();
            throw new UnauthorizedAccessException("Your permissions have been changed. Please re-login.");
        }

        context.Succeed(requirement);
    }
}
namespace UserApplication.Services;

public interface IUserPermissionService
{
    Task<bool> IsPermissionUpdated(string userId);
}
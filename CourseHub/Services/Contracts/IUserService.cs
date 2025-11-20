using CourseHub.Models;
using System.Security.Claims;

namespace CourseHub.Services.Contracts;

public interface IUserService
{
    Task<ApplicationUser> RegisterUserAsync(string displayName, string email, string password, string role);
    Task<bool> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();
    Task AssignRoleAsync(ApplicationUser user, string role);
    Task<ApplicationUser?> GetUserByIdAsync(string id);
    string? GetUserIdByClaimsPrincipal(ClaimsPrincipal principal);
    Task<IEnumerable<ApplicationUser>> GetUsersInRoleAsync(string role);
    Task<int> GetUsersCountAsync();
}

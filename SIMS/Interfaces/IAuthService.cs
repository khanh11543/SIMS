using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Interfaces
{
    public interface IAuthService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateUserAsync(User user, string password);
        Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole);
    }
}

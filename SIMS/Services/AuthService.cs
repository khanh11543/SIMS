using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserRepository _repository;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserRepository repository, ILogger<AuthService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            _logger.LogInformation($"Attempting login for username: {username}");
            
            var user = await _repository.GetByUsernameAsync(username);
            if (user == null)
            {
                _logger.LogWarning($"User not found: {username}");
                return null;
            }
            
            if (!user.IsActive)
            {
                _logger.LogWarning($"User inactive: {username}");
                return null;
            }

            var passwordHash = PasswordHasher.HashPassword(password);
            _logger.LogInformation($"Password hash generated: {passwordHash}");
            _logger.LogInformation($"Stored hash: {user.PasswordHash}");
            
            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                _logger.LogWarning($"Password mismatch for user: {username}");
                return null;
            }

            _logger.LogInformation($"Login successful for user: {username}");
            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<User> CreateUserAsync(User user, string password)
        {
            var existingUser = await _repository.GetByUsernameAsync(user.Username);
            if (existingUser != null)
            {
                throw new InvalidOperationException($"Username {user.Username} already exists.");
            }

            user.Id = await _repository.GetNextIdAsync();
            user.PasswordHash = PasswordHasher.HashPassword(password);
            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            return await _repository.AddAsync(user);
        }

        public async Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole)
        {
            var user = await _repository.GetByIdAsync(userId);
            return user != null && user.IsActive && user.Role >= requiredRole;
        }
    }
}

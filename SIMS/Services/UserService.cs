using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync(bool includeInactive = false)
        {
            var users = await _userRepository.GetAllAsync();
            return includeInactive ? users : users.Where(u => u.IsActive);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _userRepository.GetByUsernameAsync(username);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var users = await _userRepository.GetAllAsync();
            return users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.IsActive);
        }

        public async Task<bool> CreateAsync(User user)
        {
            try
            {
                user.Id = await _userRepository.GetNextIdAsync();
                user.CreatedAt = DateTime.Now;
                user.IsActive = true;
                await _userRepository.AddAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(User user)
        {
            try
            {
                await _userRepository.UpdateAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null || !user.IsActive)
                    return false;

                user.IsActive = false;
                await _userRepository.UpdateAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RestoreAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null || user.IsActive)
                    return false;

                user.IsActive = true;
                await _userRepository.UpdateAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
        {
            var users = await GetAllUsersAsync(includeInactive: true);
            return users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) 
                && (!excludeId.HasValue || u.Id != excludeId.Value));
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var users = await GetAllUsersAsync(includeInactive: true);
            return users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) 
                && (!excludeId.HasValue || u.Id != excludeId.Value));
        }
    }
}

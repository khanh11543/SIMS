using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class UserRepository : CsvRepository<User>
    {
        public UserRepository(ICsvDataAccess<User> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "users.csv"))
        {
        }

        public override async Task<User?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_data.FirstOrDefault(u => u.Id == id));
        }

        public override async Task<User> UpdateAsync(User entity)
        {
            var existingUser = await GetByIdAsync(entity.Id);
            if (existingUser != null)
            {
                var index = _data.IndexOf(existingUser);
                if (index >= 0)
                {
                    _data[index] = entity;
                }
            }
            await SaveAsync();
            return entity;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return false;

            user.IsActive = false;
            await SaveAsync();
            return true;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await Task.FromResult(_data.FirstOrDefault(u => u.Username == username && u.IsActive));
        }

        public async Task<int> GetNextIdAsync()
        {
            return await Task.FromResult(_data.Any() ? _data.Max(u => u.Id) + 1 : 1);
        }
    }
}

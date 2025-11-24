using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class FacultyService : IFacultyService
    {
        private readonly FacultyRepository _repository;
        private readonly IAuthService _authService;

        public FacultyService(FacultyRepository repository, IAuthService authService)
        {
            _repository = repository;
            _authService = authService;
        }

        public async Task<IEnumerable<Faculty>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Faculty?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Faculty?> GetByCodeAsync(string code)
        {
            return await _repository.GetByCodeAsync(code);
        }

        public async Task<bool> CreateAsync(Faculty faculty)
        {
            var faculties = await _repository.GetAllAsync();
            faculty.Id = faculties.Any() ? faculties.Max(f => f.Id) + 1 : 1;
            faculty.CreatedAt = DateTime.Now;
            await _repository.AddAsync(faculty);

            // Create user account for faculty admin (if email is provided)
            if (!string.IsNullOrEmpty(faculty.Email))
            {
                try
                {
                    var user = new User
                    {
                        Username = faculty.Email,
                        Email = faculty.Email,
                        FullName = faculty.Dean ?? faculty.FacultyName,
                        Role = UserRole.FacultyAdmin,
                        IsActive = true
                    };
                    await _authService.CreateUserAsync(user, "123456"); // Default password
                }
                catch (Exception)
                {
                    // User creation failed, but faculty is already created
                }
            }

            return true;
        }

        public async Task<bool> UpdateAsync(Faculty faculty)
        {
            await _repository.UpdateAsync(faculty);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}

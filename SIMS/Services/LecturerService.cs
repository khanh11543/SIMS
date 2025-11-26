using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class LecturerService : ILecturerService
    {
        private readonly LecturerRepository _repository;
        private readonly IAuthService _authService;

        public LecturerService(LecturerRepository repository, IAuthService authService)
        {
            _repository = repository;
            _authService = authService;
        }

        public async Task<IEnumerable<Lecturer>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Lecturer?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Lecturer?> GetByUserIdAsync(int userId)
        {
            var lecturers = await _repository.GetAllAsync();
            return lecturers.FirstOrDefault(l => l.UserId == userId);
        }

        public async Task<Lecturer?> GetByCodeAsync(string code)
        {
            return await _repository.GetByCodeAsync(code);
        }

        public async Task<Lecturer?> GetByEmailAsync(string email)
        {
            return await _repository.GetByEmailAsync(email);
        }

        public async Task<IEnumerable<Lecturer>> GetByFacultyAsync(int facultyId)
        {
            return await _repository.GetByFacultyAsync(facultyId);
        }

        public async Task<bool> CreateAsync(Lecturer lecturer)
        {
            var lecturers = await _repository.GetAllAsync();
            lecturer.Id = lecturers.Any() ? lecturers.Max(l => l.Id) + 1 : 1;
            await _repository.AddAsync(lecturer);

            // Create user account for lecturer
            try
            {
                var user = new User
                {
                    Username = lecturer.Email,
                    Email = lecturer.Email,
                    FullName = lecturer.FullName,
                    Role = UserRole.Lecturer,
                    IsActive = true
                };
                var createdUser = await _authService.CreateUserAsync(user, "123456"); // Default password
                lecturer.UserId = createdUser.Id;
                await _repository.UpdateAsync(lecturer);
            }
            catch (Exception)
            {
                // User creation failed, but lecturer is already created
                lecturer.UserId = 0;
            }

            return true;
        }

        public async Task<bool> UpdateAsync(Lecturer lecturer)
        {
            await _repository.UpdateAsync(lecturer);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}

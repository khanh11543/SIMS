using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentRepository _repository;
        private readonly IAuthService _authService;

        public StudentService(StudentRepository repository, IAuthService authService)
        {
            _repository = repository;
            _authService = authService;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            var students = await _repository.GetAllAsync();
            return students.Where(s => s.IsActive);
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Student?> GetStudentByCodeAsync(string studentCode)
        {
            return await _repository.GetByStudentCodeAsync(studentCode);
        }

        public async Task<Student?> GetStudentByUserIdAsync(int userId)
        {
            var students = await _repository.GetAllAsync();
            return students.FirstOrDefault(s => s.UserId == userId);
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            if (await StudentCodeExistsAsync(student.StudentCode))
            {
                throw new InvalidOperationException($"Student with code {student.StudentCode} already exists.");
            }

            student.Id = await _repository.GetNextIdAsync();
            var createdStudent = await _repository.AddAsync(student);

            // Create user account for student
            try
            {
                var user = new User
                {
                    Username = student.Email,
                    Email = student.Email,
                    FullName = student.FullName,
                    Role = UserRole.Student,
                    IsActive = true
                };
                var createdUser = await _authService.CreateUserAsync(user, "123456"); // Default password
                student.UserId = createdUser.Id;
                await _repository.UpdateAsync(student);
            }
            catch (Exception)
            {
                // User creation failed, but student is already created
                // You might want to log this or handle it differently
            }

            return createdStudent;
        }

        public async Task<Student> UpdateStudentAsync(Student student)
        {
            var existing = await _repository.GetByIdAsync(student.Id);
            if (existing == null)
            {
                throw new InvalidOperationException($"Student with ID {student.Id} not found.");
            }

            return await _repository.UpdateAsync(student);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> StudentCodeExistsAsync(string studentCode)
        {
            var student = await _repository.GetByStudentCodeAsync(studentCode);
            return student != null && student.IsActive;
        }

        public async Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm)
        {
            var students = await GetAllStudentsAsync();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return students;
            }

            searchTerm = searchTerm.ToLower();
            return students.Where(s =>
                s.StudentCode.ToLower().Contains(searchTerm) ||
                s.FullName.ToLower().Contains(searchTerm) ||
                s.Email.ToLower().Contains(searchTerm) ||
                s.Major.ToLower().Contains(searchTerm));
        }
    }
}

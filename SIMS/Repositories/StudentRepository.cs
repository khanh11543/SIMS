using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class StudentRepository : CsvRepository<Student>
    {
        public StudentRepository(ICsvDataAccess<Student> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "students.csv"))
        {
        }

        public override async Task<Student?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_data.FirstOrDefault(s => s.Id == id && s.IsActive));
        }

        public override async Task<Student> UpdateAsync(Student entity)
        {
            var existingStudent = await GetByIdAsync(entity.Id);
            if (existingStudent != null)
            {
                var index = _data.IndexOf(existingStudent);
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
            var student = await GetByIdAsync(id);
            if (student == null) return false;

            student.IsActive = false;
            await SaveAsync();
            return true;
        }

        public async Task<Student?> GetByStudentCodeAsync(string studentCode)
        {
            return await Task.FromResult(_data.FirstOrDefault(s => s.StudentCode == studentCode && s.IsActive));
        }

        public async Task<Student?> GetByUserIdAsync(int userId)
        {
            return await Task.FromResult(_data.FirstOrDefault(s => s.UserId == userId && s.IsActive));
        }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await Task.FromResult(_data.FirstOrDefault(s => s.Email == email && s.IsActive));
        }

        public async Task<int> GetNextIdAsync()
        {
            return await Task.FromResult(_data.Any() ? _data.Max(s => s.Id) + 1 : 1);
        }
    }
}

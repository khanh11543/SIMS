using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class LecturerRepository : CsvRepository<Lecturer>
    {
        public LecturerRepository(ICsvDataAccess<Lecturer> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "lecturers.csv"))
        {
        }

        public override async Task<Lecturer?> GetByIdAsync(int id)
        {
            var lecturers = await GetAllAsync();
            return lecturers.FirstOrDefault(l => l.Id == id);
        }

        public override async Task<Lecturer> UpdateAsync(Lecturer entity)
        {
            var existingLecturer = await GetByIdAsync(entity.Id);
            if (existingLecturer != null)
            {
                var index = _data.IndexOf(existingLecturer);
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
            var lecturer = await GetByIdAsync(id);
            if (lecturer != null)
            {
                _data.Remove(lecturer);
                await _csvDataAccess.WriteAsync(_filePath, _data);
                return true;
            }
            return false;
        }

        public async Task<Lecturer?> GetByCodeAsync(string code)
        {
            var lecturers = await GetAllAsync();
            return lecturers.FirstOrDefault(l => l.LecturerCode.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Lecturer?> GetByEmailAsync(string email)
        {
            var lecturers = await GetAllAsync();
            return lecturers.FirstOrDefault(l => l.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<IEnumerable<Lecturer>> GetByFacultyAsync(int facultyId)
        {
            var lecturers = await GetAllAsync();
            return lecturers.Where(l => l.FacultyId == facultyId);
        }
    }
}

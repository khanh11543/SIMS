using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class FacultyRepository : CsvRepository<Faculty>
    {
        public FacultyRepository(ICsvDataAccess<Faculty> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "faculties.csv"))
        {
        }

        public override async Task<Faculty?> GetByIdAsync(int id)
        {
            var faculties = await GetAllAsync();
            return faculties.FirstOrDefault(f => f.Id == id);
        }

        public override async Task<Faculty> UpdateAsync(Faculty entity)
        {
            var existingFaculty = await GetByIdAsync(entity.Id);
            if (existingFaculty != null)
            {
                var index = _data.IndexOf(existingFaculty);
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
            var faculty = await GetByIdAsync(id);
            if (faculty != null)
            {
                _data.Remove(faculty);
                await _csvDataAccess.WriteAsync(_filePath, _data);
                return true;
            }
            return false;
        }

        public async Task<Faculty?> GetByCodeAsync(string code)
        {
            var faculties = await GetAllAsync();
            return faculties.FirstOrDefault(f => f.FacultyCode.Equals(code, StringComparison.OrdinalIgnoreCase));
        }
    }
}

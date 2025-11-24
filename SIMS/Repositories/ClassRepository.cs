using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class ClassRepository : CsvRepository<Class>
    {
        public ClassRepository(ICsvDataAccess<Class> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "classes.csv"))
        {
        }

        public override async Task<Class?> GetByIdAsync(int id)
        {
            var classes = await GetAllAsync();
            return classes.FirstOrDefault(c => c.Id == id);
        }

        public override async Task<Class> UpdateAsync(Class entity)
        {
            var existingClass = await GetByIdAsync(entity.Id);
            if (existingClass != null)
            {
                var index = _data.IndexOf(existingClass);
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
            var @class = await GetByIdAsync(id);
            if (@class != null)
            {
                _data.Remove(@class);
                await _csvDataAccess.WriteAsync(_filePath, _data);
                return true;
            }
            return false;
        }

        public async Task<Class?> GetByCodeAsync(string code)
        {
            var classes = await GetAllAsync();
            return classes.FirstOrDefault(c => c.ClassCode.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<IEnumerable<Class>> GetByCourseAsync(int courseId)
        {
            var classes = await GetAllAsync();
            return classes.Where(c => c.CourseId == courseId && c.IsActive);
        }

        public async Task<IEnumerable<Class>> GetByLecturerAsync(int lecturerId)
        {
            var classes = await GetAllAsync();
            return classes.Where(c => c.LecturerId == lecturerId && c.IsActive);
        }

        public async Task<IEnumerable<Class>> GetAvailableClassesAsync()
        {
            var classes = await GetAllAsync();
            return classes.Where(c => c.IsActive && c.CurrentStudents < c.MaxStudents);
        }
    }
}

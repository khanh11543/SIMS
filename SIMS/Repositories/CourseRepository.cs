using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class CourseRepository : CsvRepository<Course>
    {
        public CourseRepository(ICsvDataAccess<Course> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "courses.csv"))
        {
        }

        public override async Task<Course?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_data.FirstOrDefault(c => c.Id == id));
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var course = await GetByIdAsync(id);
            if (course == null) return false;

            course.IsActive = false;
            await SaveAsync();
            return true;
        }

        public async Task<Course?> GetByCourseCodeAsync(string courseCode)
        {
            return await Task.FromResult(_data.FirstOrDefault(c => c.CourseCode == courseCode));
        }

        public async Task<int> GetNextIdAsync()
        {
            return await Task.FromResult(_data.Any() ? _data.Max(c => c.Id) + 1 : 1);
        }
    }
}

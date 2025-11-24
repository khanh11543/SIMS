using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class EnrollmentRepository : CsvRepository<Enrollment>
    {
        public EnrollmentRepository(ICsvDataAccess<Enrollment> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "enrollments.csv"))
        {
        }

        public override async Task<Enrollment?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_data.FirstOrDefault(e => e.Id == id));
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var enrollment = _data.FirstOrDefault(e => e.Id == id);
            if (enrollment == null) return false;

            _data.Remove(enrollment);
            await SaveAsync();
            return true;
        }

        public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            return await Task.FromResult(_data.Where(e => e.StudentId == studentId));
        }

        public async Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId)
        {
            return await Task.FromResult(_data.Where(e => e.CourseId == courseId));
        }

        public async Task<int> GetNextIdAsync()
        {
            return await Task.FromResult(_data.Any() ? _data.Max(e => e.Id) + 1 : 1);
        }
    }
}

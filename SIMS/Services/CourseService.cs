using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class CourseService : ICourseService
    {
        private readonly CourseRepository _repository;

        public CourseService(CourseRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            var courses = await _repository.GetAllAsync();
            return courses.Where(c => c.IsActive);
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Course?> GetCourseByCodeAsync(string courseCode)
        {
            return await _repository.GetByCourseCodeAsync(courseCode);
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            if (await CourseCodeExistsAsync(course.CourseCode))
            {
                throw new InvalidOperationException($"Course with code {course.CourseCode} already exists.");
            }

            course.Id = await _repository.GetNextIdAsync();
            return await _repository.AddAsync(course);
        }

        public async Task<Course> UpdateCourseAsync(Course course)
        {
            var existing = await _repository.GetByIdAsync(course.Id);
            if (existing == null)
            {
                throw new InvalidOperationException($"Course with ID {course.Id} not found.");
            }

            return await _repository.UpdateAsync(course);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> CourseCodeExistsAsync(string courseCode)
        {
            var course = await _repository.GetByCourseCodeAsync(courseCode);
            return course != null && course.IsActive;
        }

        public async Task<IEnumerable<Course>> GetAvailableCoursesAsync()
        {
            var courses = await GetAllCoursesAsync();
            return courses.Where(c => c.IsActive);
        }
    }
}

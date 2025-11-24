using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class ClassService : IClassService
    {
        private readonly ClassRepository _repository;

        public ClassService(ClassRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Class>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Class?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Class?> GetByCodeAsync(string code)
        {
            return await _repository.GetByCodeAsync(code);
        }

        public async Task<IEnumerable<Class>> GetByCourseAsync(int courseId)
        {
            return await _repository.GetByCourseAsync(courseId);
        }

        public async Task<IEnumerable<Class>> GetByLecturerAsync(int lecturerId)
        {
            return await _repository.GetByLecturerAsync(lecturerId);
        }

        public async Task<IEnumerable<Class>> GetAvailableClassesAsync()
        {
            return await _repository.GetAvailableClassesAsync();
        }

        public async Task<bool> CreateAsync(Class @class)
        {
            var classes = await _repository.GetAllAsync();
            @class.Id = classes.Any() ? classes.Max(c => c.Id) + 1 : 1;
            @class.CurrentStudents = 0;
            await _repository.AddAsync(@class);
            return true;
        }

        public async Task<bool> UpdateAsync(Class @class)
        {
            await _repository.UpdateAsync(@class);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> HasAvailableSlots(int classId)
        {
            var @class = await GetByIdAsync(classId);
            return @class != null && @class.CurrentStudents < @class.MaxStudents && @class.IsActive;
        }

        public async Task<bool> IncrementStudentCount(int classId)
        {
            var @class = await GetByIdAsync(classId);
            if (@class == null || @class.CurrentStudents >= @class.MaxStudents)
                return false;

            @class.CurrentStudents++;
            await UpdateAsync(@class);
            return true;
        }

        public async Task<bool> DecrementStudentCount(int classId)
        {
            var @class = await GetByIdAsync(classId);
            if (@class == null || @class.CurrentStudents <= 0)
                return false;

            @class.CurrentStudents--;
            await UpdateAsync(@class);
            return true;
        }
    }
}

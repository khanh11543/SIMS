using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IClassService
    {
        Task<IEnumerable<Class>> GetAllAsync();
        Task<Class?> GetByIdAsync(int id);
        Task<Class?> GetByCodeAsync(string code);
        Task<IEnumerable<Class>> GetByCourseAsync(int courseId);
        Task<IEnumerable<Class>> GetByLecturerAsync(int lecturerId);
        Task<IEnumerable<Class>> GetAvailableClassesAsync(); // Classes with available slots
        Task<bool> CreateAsync(Class @class);
        Task<bool> UpdateAsync(Class @class);
        Task<bool> DeleteAsync(int id);
        Task<bool> HasAvailableSlots(int classId);
        Task<bool> IncrementStudentCount(int classId);
        Task<bool> DecrementStudentCount(int classId);
    }
}

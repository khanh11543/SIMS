using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IGradeService
    {
        Task<IEnumerable<Grade>> GetAllAsync();
        Task<Grade?> GetByIdAsync(int id);
        Task<Grade?> GetByEnrollmentIdAsync(int enrollmentId);
        Task<IEnumerable<Grade>> GetByClassIdAsync(int classId);
        Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId);
        Task<Grade> CreateAsync(Grade grade);
        Task<Grade> UpdateAsync(Grade grade);
        Task<bool> DeleteAsync(int id);
        Task<Grade> CreateOrUpdateAsync(Grade grade);
        Task<double> CalculateAttendanceScoreAsync(int enrollmentId);
    }
}

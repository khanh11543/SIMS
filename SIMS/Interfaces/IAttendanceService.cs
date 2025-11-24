using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IAttendanceService
    {
        Task<IEnumerable<Attendance>> GetAllAsync();
        Task<Attendance?> GetByIdAsync(int id);
        Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId);
        Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Attendance>> GetByClassAndDateAsync(int classId, DateTime date);
        Task<IEnumerable<Attendance>> GetByClassAndStudentAsync(int classId, int studentId);
        Task<Attendance> CreateAsync(Attendance attendance);
        Task<Attendance> UpdateAsync(Attendance attendance);
        Task<bool> DeleteAsync(int id);
        Task<Dictionary<int, Dictionary<DateTime, Attendance>>> GetAttendanceReportAsync(int classId);
        Task<bool> BulkCreateOrUpdateAsync(List<Attendance> attendances);
    }
}

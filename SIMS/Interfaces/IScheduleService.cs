using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IScheduleService
    {
        Task<IEnumerable<Schedule>> GetAllAsync();
        Task<Schedule?> GetByIdAsync(int id);
        Task<IEnumerable<Schedule>> GetByClassIdAsync(int classId);
        Task<IEnumerable<Schedule>> GetByClassAsync(int classId); // Changed from GetByCourseAsync
        Task<IEnumerable<Schedule>> GetByRoomAsync(int roomId);
        Task<IEnumerable<Schedule>> GetByDayAsync(string dayOfWeek);
        Task<bool> CreateAsync(Schedule schedule);
        Task<bool> UpdateAsync(Schedule schedule);
        Task<bool> DeleteAsync(int id);
        Task<bool> IsRoomAvailableAsync(int roomId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, int? excludeScheduleId = null);
    }
}

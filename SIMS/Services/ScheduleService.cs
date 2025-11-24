using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly ScheduleRepository _repository;

        public ScheduleService(ScheduleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Schedule>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Schedule?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Schedule>> GetByClassIdAsync(int classId)
        {
            return await _repository.GetByClassAsync(classId);
        }

        public async Task<IEnumerable<Schedule>> GetByClassAsync(int classId)
        {
            return await _repository.GetByClassAsync(classId);
        }

        public async Task<IEnumerable<Schedule>> GetByRoomAsync(int roomId)
        {
            return await _repository.GetByRoomAsync(roomId);
        }

        public async Task<IEnumerable<Schedule>> GetByDayAsync(string dayOfWeek)
        {
            return await _repository.GetByDayAsync(dayOfWeek);
        }

        public async Task<bool> CreateAsync(Schedule schedule)
        {
            var schedules = await _repository.GetAllAsync();
            schedule.Id = schedules.Any() ? schedules.Max(s => s.Id) + 1 : 1;
            await _repository.AddAsync(schedule);
            return true;
        }

        public async Task<bool> UpdateAsync(Schedule schedule)
        {
            await _repository.UpdateAsync(schedule);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, int? excludeScheduleId = null)
        {
            var schedules = await GetByRoomAsync(roomId);
            schedules = schedules.Where(s => s.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase) && s.IsActive);

            if (excludeScheduleId.HasValue)
            {
                schedules = schedules.Where(s => s.Id != excludeScheduleId.Value);
            }

            foreach (var schedule in schedules)
            {
                // Check for time overlap
                if ((startTime >= schedule.StartTime && startTime < schedule.EndTime) ||
                    (endTime > schedule.StartTime && endTime <= schedule.EndTime) ||
                    (startTime <= schedule.StartTime && endTime >= schedule.EndTime))
                {
                    return false; // Time conflict
                }
            }

            return true; // Room is available
        }
    }
}

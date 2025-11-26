using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class ScheduleRepository : CsvRepository<Schedule>
    {
        public ScheduleRepository(ICsvDataAccess<Schedule> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "schedules.csv"))
        {
        }

        public override async Task<Schedule?> GetByIdAsync(int id)
        {
            var schedules = await GetAllAsync();
            return schedules.FirstOrDefault(s => s.Id == id);
        }

        public override async Task<Schedule> UpdateAsync(Schedule entity)
        {
            var existingSchedule = await GetByIdAsync(entity.Id);
            if (existingSchedule != null)
            {
                var index = _data.IndexOf(existingSchedule);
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
            var schedule = await GetByIdAsync(id);
            if (schedule != null)
            {
                _data.Remove(schedule);
                await _csvDataAccess.WriteAsync(_filePath, _data);
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Schedule>> GetByClassAsync(int classId)
        {
            var schedules = await GetAllAsync();
            return schedules.Where(s => s.ClassId == classId);
        }

        public async Task<IEnumerable<Schedule>> GetByRoomAsync(int roomId)
        {
            var schedules = await GetAllAsync();
            return schedules.Where(s => s.RoomId == roomId);
        }

        public async Task<IEnumerable<Schedule>> GetByDayAsync(string dayOfWeek)
        {
            var schedules = await GetAllAsync();
            return schedules.Where(s => s.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase));
        }
    }
}

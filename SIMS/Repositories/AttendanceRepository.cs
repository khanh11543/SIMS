using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class AttendanceRepository : CsvRepository<Attendance>
    {
        public AttendanceRepository(ICsvDataAccess<Attendance> csvDataAccess) : base(csvDataAccess, "Data/attendances.csv")
        {
        }

        public override async Task<Attendance?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_data.FirstOrDefault(a => a.Id == id));
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var entity = _data.FirstOrDefault(a => a.Id == id);
            if (entity != null)
            {
                _data.Remove(entity);
                await SaveAsync();
                return true;
            }
            return false;
        }

        public override async Task<Attendance> UpdateAsync(Attendance entity)
        {
            var existing = _data.FirstOrDefault(a => a.Id == entity.Id);
            if (existing != null)
            {
                var index = _data.IndexOf(existing);
                _data[index] = entity;
                await SaveAsync();
            }
            return entity;
        }
    }
}

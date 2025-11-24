using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class RoomRepository : CsvRepository<Room>
    {
        public RoomRepository(ICsvDataAccess<Room> csvDataAccess, IConfiguration configuration)
            : base(csvDataAccess, Path.Combine(configuration["DataPath"] ?? "Data", "rooms.csv"))
        {
        }

        public override async Task<Room?> GetByIdAsync(int id)
        {
            var rooms = await GetAllAsync();
            return rooms.FirstOrDefault(r => r.Id == id);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var room = await GetByIdAsync(id);
            if (room != null)
            {
                _data.Remove(room);
                await _csvDataAccess.WriteAsync(_filePath, _data);
                return true;
            }
            return false;
        }

        public async Task<Room?> GetByCodeAsync(string code)
        {
            var rooms = await GetAllAsync();
            return rooms.FirstOrDefault(r => r.RoomCode.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<IEnumerable<Room>> GetByBuildingAsync(string building)
        {
            var rooms = await GetAllAsync();
            return rooms.Where(r => r.Building.Equals(building, StringComparison.OrdinalIgnoreCase));
        }
    }
}

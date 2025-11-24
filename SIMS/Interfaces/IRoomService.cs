using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task<Room?> GetByCodeAsync(string code);
        Task<IEnumerable<Room>> GetByBuildingAsync(string building);
        Task<bool> CreateAsync(Room room);
        Task<bool> UpdateAsync(Room room);
        Task<bool> DeleteAsync(int id);
    }
}

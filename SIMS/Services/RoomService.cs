using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class RoomService : IRoomService
    {
        private readonly RoomRepository _repository;

        public RoomService(RoomRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Room?> GetByCodeAsync(string code)
        {
            return await _repository.GetByCodeAsync(code);
        }

        public async Task<IEnumerable<Room>> GetByBuildingAsync(string building)
        {
            return await _repository.GetByBuildingAsync(building);
        }

        public async Task<bool> CreateAsync(Room room)
        {
            var rooms = await _repository.GetAllAsync();
            room.Id = rooms.Any() ? rooms.Max(r => r.Id) + 1 : 1;
            await _repository.AddAsync(room);
            return true;
        }

        public async Task<bool> UpdateAsync(Room room)
        {
            await _repository.UpdateAsync(room);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}

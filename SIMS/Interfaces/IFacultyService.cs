using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IFacultyService
    {
        Task<IEnumerable<Faculty>> GetAllAsync();
        Task<Faculty?> GetByIdAsync(int id);
        Task<Faculty?> GetByCodeAsync(string code);
        Task<bool> CreateAsync(Faculty faculty);
        Task<bool> UpdateAsync(Faculty faculty);
        Task<bool> DeleteAsync(int id);
    }
}

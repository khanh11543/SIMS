using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface ILecturerService
    {
        Task<IEnumerable<Lecturer>> GetAllAsync();
        Task<Lecturer?> GetByIdAsync(int id);
        Task<Lecturer?> GetByUserIdAsync(int userId);
        Task<Lecturer?> GetByCodeAsync(string code);
        Task<Lecturer?> GetByEmailAsync(string email);
        Task<IEnumerable<Lecturer>> GetByFacultyAsync(int facultyId);
        Task<bool> CreateAsync(Lecturer lecturer);
        Task<bool> UpdateAsync(Lecturer lecturer);
        Task<bool> DeleteAsync(int id);
    }
}

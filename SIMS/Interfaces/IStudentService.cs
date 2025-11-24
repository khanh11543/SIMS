using SIMS.Models;

namespace SIMS.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> GetStudentByCodeAsync(string studentCode);
        Task<Student?> GetStudentByUserIdAsync(int userId);
        Task<Student> CreateStudentAsync(Student student);
        Task<Student> UpdateStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);
        Task<bool> StudentCodeExistsAsync(string studentCode);
        Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm);
    }
}

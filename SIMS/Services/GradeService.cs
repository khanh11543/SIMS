using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Services
{
    public class GradeService : IGradeService
    {
        private readonly IRepository<Grade> _repository;
        private readonly IAttendanceService _attendanceService;
        private readonly IEnrollmentService _enrollmentService;

        public GradeService(
            IRepository<Grade> repository,
            IAttendanceService attendanceService,
            IEnrollmentService enrollmentService)
        {
            _repository = repository;
            _attendanceService = attendanceService;
            _enrollmentService = enrollmentService;
        }

        public async Task<IEnumerable<Grade>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Grade?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Grade?> GetByEnrollmentIdAsync(int enrollmentId)
        {
            var all = await _repository.GetAllAsync();
            return all.FirstOrDefault(g => g.EnrollmentId == enrollmentId);
        }

        public async Task<IEnumerable<Grade>> GetByClassIdAsync(int classId)
        {
            var all = await _repository.GetAllAsync();
            return all.Where(g => g.ClassId == classId);
        }

        public async Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId)
        {
            var all = await _repository.GetAllAsync();
            return all.Where(g => g.StudentId == studentId);
        }

        public async Task<Grade> CreateAsync(Grade grade)
        {
            var all = await _repository.GetAllAsync();
            grade.Id = all.Any() ? all.Max(g => g.Id) + 1 : 1;
            grade.UpdatedAt = DateTime.Now;
            return await _repository.AddAsync(grade);
        }

        public async Task<Grade> UpdateAsync(Grade grade)
        {
            grade.UpdatedAt = DateTime.Now;
            return await _repository.UpdateAsync(grade);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<Grade> CreateOrUpdateAsync(Grade grade)
        {
            var existing = await GetByEnrollmentIdAsync(grade.EnrollmentId);
            if (existing != null)
            {
                existing.AttendanceScore = grade.AttendanceScore;
                existing.AttendanceWeight = grade.AttendanceWeight;
                existing.RegularScore = grade.RegularScore;
                existing.RegularWeight = grade.RegularWeight;
                existing.MidtermScore = grade.MidtermScore;
                existing.MidtermWeight = grade.MidtermWeight;
                existing.FinalScore = grade.FinalScore;
                existing.FinalWeight = grade.FinalWeight;
                existing.Notes = grade.Notes;
                existing.UpdatedBy = grade.UpdatedBy;
                return await UpdateAsync(existing);
            }
            else
            {
                return await CreateAsync(grade);
            }
        }

        public async Task<double> CalculateAttendanceScoreAsync(int enrollmentId)
        {
            var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null)
                return 0;

            var attendances = await _attendanceService.GetByClassAndStudentAsync(enrollment.ClassId, enrollment.StudentId);
            var attendanceList = attendances.ToList();

            if (!attendanceList.Any())
                return 10; // Full score if no attendance records yet

            var totalSessions = attendanceList.Count;
            var presentCount = attendanceList.Count(a => a.Status == AttendanceStatus.Present);
            var lateCount = attendanceList.Count(a => a.Status == AttendanceStatus.Late);
            var excusedCount = attendanceList.Count(a => a.Status == AttendanceStatus.Excused);

            // Calculate attendance score
            // Present = 1 point, Late = 0.5 point, Excused = 0.75 point, Absent = 0 point
            var totalPoints = presentCount + (lateCount * 0.5) + (excusedCount * 0.75);
            var attendancePercentage = (totalPoints / totalSessions) * 100;

            // Convert to score out of 10
            if (attendancePercentage >= 95) return 10;
            if (attendancePercentage >= 90) return 9;
            if (attendancePercentage >= 85) return 8;
            if (attendancePercentage >= 80) return 7;
            if (attendancePercentage >= 75) return 6;
            if (attendancePercentage >= 70) return 5;
            if (attendancePercentage >= 60) return 4;
            if (attendancePercentage >= 50) return 3;
            return Math.Round(attendancePercentage / 10, 1);
        }
    }
}

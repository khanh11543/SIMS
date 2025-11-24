using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IRepository<Attendance> _attendanceRepository;

        public AttendanceService(IRepository<Attendance> attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<IEnumerable<Attendance>> GetAllAsync()
        {
            return await _attendanceRepository.GetAllAsync();
        }

        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _attendanceRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId)
        {
            var all = await _attendanceRepository.GetAllAsync();
            return all.Where(a => a.ClassId == classId).OrderByDescending(a => a.Date);
        }

        public async Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId)
        {
            var all = await _attendanceRepository.GetAllAsync();
            return all.Where(a => a.StudentId == studentId).OrderByDescending(a => a.Date);
        }

        public async Task<IEnumerable<Attendance>> GetByClassAndDateAsync(int classId, DateTime date)
        {
            var all = await _attendanceRepository.GetAllAsync();
            return all.Where(a => a.ClassId == classId && a.Date.Date == date.Date);
        }

        public async Task<IEnumerable<Attendance>> GetByClassAndStudentAsync(int classId, int studentId)
        {
            var all = await _attendanceRepository.GetAllAsync();
            return all.Where(a => a.ClassId == classId && a.StudentId == studentId).OrderByDescending(a => a.Date);
        }

        public async Task<Attendance> CreateAsync(Attendance attendance)
        {
            var all = await _attendanceRepository.GetAllAsync();
            attendance.Id = all.Any() ? all.Max(a => a.Id) + 1 : 1;
            attendance.CreatedAt = DateTime.Now;
            return await _attendanceRepository.AddAsync(attendance);
        }

        public async Task<Attendance> UpdateAsync(Attendance attendance)
        {
            attendance.UpdatedAt = DateTime.Now;
            return await _attendanceRepository.UpdateAsync(attendance);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _attendanceRepository.DeleteAsync(id);
        }

        public async Task<Dictionary<int, Dictionary<DateTime, Attendance>>> GetAttendanceReportAsync(int classId)
        {
            var attendances = await GetByClassIdAsync(classId);
            var report = new Dictionary<int, Dictionary<DateTime, Attendance>>();

            foreach (var attendance in attendances)
            {
                if (!report.ContainsKey(attendance.StudentId))
                {
                    report[attendance.StudentId] = new Dictionary<DateTime, Attendance>();
                }
                report[attendance.StudentId][attendance.Date.Date] = attendance;
            }

            return report;
        }

        public async Task<bool> BulkCreateOrUpdateAsync(List<Attendance> attendances)
        {
            foreach (var attendance in attendances)
            {
                var existing = (await GetByClassAndDateAsync(attendance.ClassId, attendance.Date))
                    .FirstOrDefault(a => a.StudentId == attendance.StudentId && a.ScheduleId == attendance.ScheduleId);

                if (existing != null)
                {
                    attendance.Id = existing.Id;
                    attendance.CreatedAt = existing.CreatedAt;
                    await UpdateAsync(attendance);
                }
                else
                {
                    await CreateAsync(attendance);
                }
            }
            return true;
        }
    }
}

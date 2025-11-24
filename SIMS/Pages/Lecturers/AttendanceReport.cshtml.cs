using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class AttendanceReportModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly IAttendanceService _attendanceService;
        private readonly ILecturerService _lecturerService;
        private readonly IScheduleService _scheduleService;

        public AttendanceReportModel(
            IClassService classService,
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            IAttendanceService attendanceService,
            ILecturerService lecturerService,
            IScheduleService scheduleService)
        {
            _classService = classService;
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _attendanceService = attendanceService;
            _lecturerService = lecturerService;
            _scheduleService = scheduleService;
        }

        public Class Class { get; set; } = new Class();
        public Course Course { get; set; } = new Course();
        public List<StudentAttendanceRecord> StudentRecords { get; set; } = new List<StudentAttendanceRecord>();
        public List<DateTime> AttendanceDates { get; set; } = new List<DateTime>();
        public int TotalSessions { get; set; }

        public class StudentAttendanceRecord
        {
            public Student Student { get; set; } = new Student();
            public Dictionary<DateTime, Attendance?> AttendanceByDate { get; set; } = new Dictionary<DateTime, Attendance?>();
            public int PresentCount { get; set; }
            public int AbsentCount { get; set; }
            public int LateCount { get; set; }
            public int ExcusedCount { get; set; }
            public double AttendancePercentage { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            var userRole = SessionHelper.GetUserRole(HttpContext);

            if (userId == null || userRole != UserRole.Lecturer)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var lecturer = await _lecturerService.GetByUserIdAsync(userId.Value);
            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Class = await _classService.GetByIdAsync(id);
            if (Class == null || Class.LecturerId != lecturer.Id)
            {
                TempData["ErrorMessage"] = "Class not found or you don't have access to this class.";
                return RedirectToPage("MyClasses");
            }

            Course = await _courseService.GetCourseByIdAsync(Class.CourseId);

            // Get all attendances for this class
            var allAttendances = (await _attendanceService.GetByClassIdAsync(id)).ToList();
            
            // Get unique dates
            AttendanceDates = allAttendances.Select(a => a.Date.Date).Distinct().OrderBy(d => d).ToList();
            TotalSessions = AttendanceDates.Count;

            // Get enrolled students
            var enrollments = await _enrollmentService.GetEnrollmentsByClassIdAsync(id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();

            foreach (var enrollment in activeEnrollments)
            {
                var student = await _studentService.GetStudentByIdAsync(enrollment.StudentId);
                if (student != null)
                {
                    var studentAttendances = allAttendances.Where(a => a.StudentId == student.Id).ToList();
                    var attendanceByDate = new Dictionary<DateTime, Attendance?>();

                    foreach (var date in AttendanceDates)
                    {
                        attendanceByDate[date] = studentAttendances.FirstOrDefault(a => a.Date.Date == date);
                    }

                    var presentCount = studentAttendances.Count(a => a.Status == AttendanceStatus.Present);
                    var absentCount = studentAttendances.Count(a => a.Status == AttendanceStatus.Absent);
                    var lateCount = studentAttendances.Count(a => a.Status == AttendanceStatus.Late);
                    var excusedCount = studentAttendances.Count(a => a.Status == AttendanceStatus.Excused);

                    var attendancePercentage = TotalSessions > 0 
                        ? ((double)(presentCount + lateCount) / TotalSessions) * 100 
                        : 0;

                    StudentRecords.Add(new StudentAttendanceRecord
                    {
                        Student = student,
                        AttendanceByDate = attendanceByDate,
                        PresentCount = presentCount,
                        AbsentCount = absentCount,
                        LateCount = lateCount,
                        ExcusedCount = excusedCount,
                        AttendancePercentage = attendancePercentage
                    });
                }
            }

            StudentRecords = StudentRecords.OrderBy(r => r.Student.StudentCode).ToList();

            return Page();
        }
    }
}

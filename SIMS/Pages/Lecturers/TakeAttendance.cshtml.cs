using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class TakeAttendanceModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IScheduleService _scheduleService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly IAttendanceService _attendanceService;
        private readonly ILecturerService _lecturerService;

        public TakeAttendanceModel(
            IClassService classService,
            ICourseService courseService,
            IScheduleService scheduleService,
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            IAttendanceService attendanceService,
            ILecturerService lecturerService)
        {
            _classService = classService;
            _courseService = courseService;
            _scheduleService = scheduleService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _attendanceService = attendanceService;
            _lecturerService = lecturerService;
        }

        public Class Class { get; set; } = new Class();
        public Course Course { get; set; } = new Course();
        public List<Schedule> Schedules { get; set; } = new List<Schedule>();
        public List<StudentEnrollment> Students { get; set; } = new List<StudentEnrollment>();
        public Dictionary<int, Attendance?> ExistingAttendance { get; set; } = new Dictionary<int, Attendance?>();

        [BindProperty]
        public DateTime AttendanceDate { get; set; }

        [BindProperty]
        public int SelectedScheduleId { get; set; }

        [BindProperty]
        public List<AttendanceInput> AttendanceInputs { get; set; } = new List<AttendanceInput>();

        public class StudentEnrollment
        {
            public Student Student { get; set; } = new Student();
            public Enrollment Enrollment { get; set; } = new Enrollment();
        }

        public class AttendanceInput
        {
            public int StudentId { get; set; }
            public AttendanceStatus Status { get; set; }
            public string? Notes { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id, DateTime? date, int? scheduleId)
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
            
            AttendanceDate = date ?? DateTime.Today;
            
            // Get all schedules for this class
            var allSchedules = await _scheduleService.GetByClassIdAsync(id);
            var dayOfWeek = AttendanceDate.DayOfWeek.ToString();
            
            // First, try to get schedules for the selected date's day of week
            Schedules = allSchedules
                .Where(s => s.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.TimeSlot)
                .ToList();

            // If no schedules for this day, show all schedules (for makeup classes)
            if (!Schedules.Any())
            {
                Schedules = allSchedules.OrderBy(s => s.DayOfWeek).ThenBy(s => s.TimeSlot).ToList();
            }

            if (scheduleId.HasValue)
            {
                SelectedScheduleId = scheduleId.Value;
            }
            else if (Schedules.Any())
            {
                SelectedScheduleId = Schedules.First().Id;
            }

            var enrollments = await _enrollmentService.GetEnrollmentsByClassIdAsync(id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();

            foreach (var enrollment in activeEnrollments)
            {
                var student = await _studentService.GetStudentByIdAsync(enrollment.StudentId);
                if (student != null)
                {
                    Students.Add(new StudentEnrollment
                    {
                        Student = student,
                        Enrollment = enrollment
                    });
                }
            }

            Students = Students.OrderBy(s => s.Student.StudentCode).ToList();

            // Load existing attendance for this date and schedule
            if (SelectedScheduleId > 0)
            {
                var existingAttendances = await _attendanceService.GetByClassAndDateAsync(id, AttendanceDate);
                ExistingAttendance = existingAttendances
                    .Where(a => a.ScheduleId == SelectedScheduleId)
                    .ToDictionary(a => a.StudentId, a => (Attendance?)a);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var lecturer = await _lecturerService.GetByUserIdAsync(userId.Value);
            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Class = await _classService.GetByIdAsync(id);
            if (Class == null || Class.LecturerId != lecturer.Id)
            {
                TempData["ErrorMessage"] = "Unauthorized access.";
                return RedirectToPage("MyClasses");
            }

            // Validate that the selected schedule exists and is for the correct class
            var schedule = await _scheduleService.GetByIdAsync(SelectedScheduleId);
            if (schedule == null || schedule.ClassId != id)
            {
                TempData["ErrorMessage"] = "Invalid schedule selected.";
                return RedirectToPage("TakeAttendance", new { id = id, date = AttendanceDate });
            }

            // Allow attendance for any date (for makeup classes), but log a note if it's not the regular day
            var dayOfWeek = AttendanceDate.DayOfWeek.ToString();
            if (!schedule.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase))
            {
                // This is a makeup class or special session
                TempData["InfoMessage"] = $"Note: This is being recorded as a makeup/special session. Regular schedule is on {schedule.DayOfWeek}.";
            }

            var attendances = new List<Attendance>();
            foreach (var input in AttendanceInputs)
            {
                attendances.Add(new Attendance
                {
                    ClassId = id,
                    StudentId = input.StudentId,
                    Date = AttendanceDate,
                    ScheduleId = SelectedScheduleId,
                    Status = input.Status,
                    Notes = input.Notes,
                    CreatedBy = userId.Value
                });
            }

            await _attendanceService.BulkCreateOrUpdateAsync(attendances);

            TempData["SuccessMessage"] = $"Attendance recorded successfully for {AttendanceDate.ToShortDateString()}";
            return RedirectToPage("TakeAttendance", new { id = id, date = AttendanceDate, scheduleId = SelectedScheduleId });
        }
    }
}

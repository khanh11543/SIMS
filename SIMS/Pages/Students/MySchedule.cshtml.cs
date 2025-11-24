using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Students
{
    public class MyScheduleModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;
        private readonly IClassService _classService;
        private readonly ILecturerService _lecturerService;
        private readonly IScheduleService _scheduleService;
        private readonly IRoomService _roomService;

        public MyScheduleModel(
            IStudentService studentService,
            IEnrollmentService enrollmentService,
            ICourseService courseService,
            IClassService classService,
            ILecturerService lecturerService,
            IScheduleService scheduleService,
            IRoomService roomService)
        {
            _studentService = studentService;
            _enrollmentService = enrollmentService;
            _courseService = courseService;
            _classService = classService;
            _lecturerService = lecturerService;
            _scheduleService = scheduleService;
            _roomService = roomService;
        }

        public Student? Student { get; set; }
        public List<ScheduleViewModel> Schedules { get; set; } = new List<ScheduleViewModel>();
        public DateTime CurrentWeekStart { get; set; }
        public DateTime CurrentWeekEnd { get; set; }
        public DateTime PreviousWeekStart { get; set; }
        public DateTime NextWeekStart { get; set; }

        public async Task<IActionResult> OnGetAsync(string? weekStart)
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            Student = await _studentService.GetStudentByUserIdAsync(userId.Value);
            if (Student == null)
            {
                TempData["ErrorMessage"] = "Student profile not found.";
                return Page();
            }

            // Calculate current week (Monday to Sunday)
            DateTime targetDate;
            if (!string.IsNullOrEmpty(weekStart))
            {
                if (DateTime.TryParse(weekStart, out var parsedDate))
                {
                    targetDate = parsedDate;
                }
                else
                {
                    targetDate = DateTime.Today;
                }
            }
            else
            {
                targetDate = DateTime.Today;
            }

            // Get Monday of the week
            var daysFromMonday = ((int)targetDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            CurrentWeekStart = targetDate.AddDays(-daysFromMonday);
            CurrentWeekEnd = CurrentWeekStart.AddDays(6);
            
            // Calculate previous and next week
            PreviousWeekStart = CurrentWeekStart.AddDays(-7);
            NextWeekStart = CurrentWeekStart.AddDays(7);

            var enrollments = await _enrollmentService.GetEnrollmentsByStudentIdAsync(Student.Id);
            foreach (var enrollment in enrollments)
            {
                var course = await _courseService.GetCourseByIdAsync(enrollment.CourseId);
                var @class = await _classService.GetByIdAsync(enrollment.ClassId);

                if (@class != null)
                {
                    var schedules = await _scheduleService.GetByClassIdAsync(@class.Id);
                    var lecturer = @class.LecturerId.HasValue ? await _lecturerService.GetByIdAsync(@class.LecturerId.Value) : null;

                    foreach (var schedule in schedules)
                    {
                        // Check if the current week overlaps with the schedule's date range
                        if (schedule.IsActive && 
                            schedule.StartDate <= CurrentWeekEnd && 
                            schedule.EndDate >= CurrentWeekStart)
                        {
                            var room = await _roomService.GetByIdAsync(schedule.RoomId);

                            Schedules.Add(new ScheduleViewModel
                            {
                                Schedule = schedule,
                                CourseCode = course?.CourseCode ?? "N/A",
                                CourseName = course?.CourseName ?? "N/A",
                                ClassCode = @class.ClassCode,
                                ClassName = @class.ClassName,
                                LecturerName = lecturer?.FullName ?? "N/A",
                                RoomName = room?.RoomName ?? "N/A",
                                BuildingName = room?.Building ?? "N/A",
                                DayOfWeek = schedule.DayOfWeek,
                                TimeSlot = schedule.TimeSlot
                            });
                        }
                    }
                }
            }

            return Page();
        }

        public class ScheduleViewModel
        {
            public Schedule Schedule { get; set; } = null!;
            public string CourseCode { get; set; } = string.Empty;
            public string CourseName { get; set; } = string.Empty;
            public string ClassCode { get; set; } = string.Empty;
            public string ClassName { get; set; } = string.Empty;
            public string LecturerName { get; set; } = string.Empty;
            public string RoomName { get; set; } = string.Empty;
            public string BuildingName { get; set; } = string.Empty;
            public string DayOfWeek { get; set; } = string.Empty;
            public TimeSlot TimeSlot { get; set; }
        }
    }
}

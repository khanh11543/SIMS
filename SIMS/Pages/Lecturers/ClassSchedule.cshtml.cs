using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class ClassScheduleModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IScheduleService _scheduleService;
        private readonly IRoomService _roomService;

        public ClassScheduleModel(
            ILecturerService lecturerService,
            IClassService classService,
            ICourseService courseService,
            IScheduleService scheduleService,
            IRoomService roomService)
        {
            _lecturerService = lecturerService;
            _classService = classService;
            _courseService = courseService;
            _scheduleService = scheduleService;
            _roomService = roomService;
        }

        public Class Class { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public IEnumerable<Schedule> Schedules { get; set; } = new List<Schedule>();
        public IEnumerable<Room> Rooms { get; set; } = new List<Room>();
        public DateTime CurrentWeekStart { get; set; }
        public DateTime CurrentWeekEnd { get; set; }

        public async Task<IActionResult> OnGetAsync(int id, DateTime? weekStart)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Lecturer)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Get lecturer info
            var allLecturers = await _lecturerService.GetAllAsync();
            var lecturer = allLecturers.FirstOrDefault(l => l.UserId == userId.Value);

            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Get class
            var classEntity = await _classService.GetByIdAsync(id);
            if (classEntity == null)
            {
                return NotFound();
            }
            Class = classEntity;

            // Verify lecturer teaches this class
            if (Class.LecturerId != lecturer.Id)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Load course
            var courseEntity = await _courseService.GetCourseByIdAsync(Class.CourseId);
            if (courseEntity != null)
            {
                Course = courseEntity;
            }

            // Calculate current week
            var targetDate = weekStart ?? DateTime.Today;
            var daysFromMonday = ((int)targetDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            CurrentWeekStart = targetDate.AddDays(-daysFromMonday);
            CurrentWeekEnd = CurrentWeekStart.AddDays(6);

            // Load schedules for this class
            Schedules = (await _scheduleService.GetByClassAsync(id))
                .Where(s => s.IsActive &&
                           s.StartDate <= CurrentWeekEnd &&
                           s.EndDate >= CurrentWeekStart)
                .OrderBy(s => GetDayOrder(s.DayOfWeek))
                .ThenBy(s => s.StartTime);

            // Load rooms
            Rooms = await _roomService.GetAllAsync();

            return Page();
        }

        private int GetDayOrder(string dayOfWeek)
        {
            if (Enum.TryParse<DayOfWeek>(dayOfWeek, out var day))
            {
                return day switch
                {
                    DayOfWeek.Monday => 1,
                    DayOfWeek.Tuesday => 2,
                    DayOfWeek.Wednesday => 3,
                    DayOfWeek.Thursday => 4,
                    DayOfWeek.Friday => 5,
                    DayOfWeek.Saturday => 6,
                    DayOfWeek.Sunday => 7,
                    _ => 0
                };
            }
            return 0;
        }
    }
}

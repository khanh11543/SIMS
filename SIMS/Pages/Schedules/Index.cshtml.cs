using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Schedules
{
    public class IndexModel : PageModel
    {
        private readonly IScheduleService _scheduleService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IRoomService _roomService;

        public IndexModel(IScheduleService scheduleService, IClassService classService, ICourseService courseService, IRoomService roomService)
        {
            _scheduleService = scheduleService;
            _classService = classService;
            _courseService = courseService;
            _roomService = roomService;
        }

        public IEnumerable<Schedule> Schedules { get; set; } = new List<Schedule>();
        public IEnumerable<Class> Classes { get; set; } = new List<Class>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Room> Rooms { get; set; } = new List<Room>();
        public DateTime CurrentWeekStart { get; set; }
        public DateTime CurrentWeekEnd { get; set; }

        public async Task<IActionResult> OnGetAsync(DateTime? weekStart)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Calculate current week
            var targetDate = weekStart ?? DateTime.Today;
            var daysFromMonday = ((int)targetDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            CurrentWeekStart = targetDate.AddDays(-daysFromMonday);
            CurrentWeekEnd = CurrentWeekStart.AddDays(6);

            var allSchedules = await _scheduleService.GetAllAsync();
            Schedules = allSchedules.Where(s => s.StartDate <= CurrentWeekEnd && s.EndDate >= CurrentWeekStart);
            Classes = await _classService.GetAllAsync();
            Courses = await _courseService.GetAllCoursesAsync();
            Rooms = await _roomService.GetAllAsync();
            return Page();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Schedules
{
    public class CreateModel : PageModel
    {
        private readonly IScheduleService _scheduleService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IRoomService _roomService;

        public CreateModel(IScheduleService scheduleService, IClassService classService, ICourseService courseService, IRoomService roomService)
        {
            _scheduleService = scheduleService;
            _classService = classService;
            _courseService = courseService;
            _roomService = roomService;
        }

        [BindProperty]
        public Schedule Schedule { get; set; } = new Schedule 
        { 
            IsActive = true,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddMonths(4) // Default 4-month semester
        };

        public IEnumerable<Class> Classes { get; set; } = new List<Class>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Room> Rooms { get; set; } = new List<Room>();

        public async Task<IActionResult> OnGetAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Classes = await _classService.GetAllAsync();
            Courses = await _courseService.GetAllCoursesAsync();
            Rooms = await _roomService.GetAllAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            if (!ModelState.IsValid)
            {
                Classes = await _classService.GetAllAsync();
                Courses = await _courseService.GetAllCoursesAsync();
                Rooms = await _roomService.GetAllAsync();
                return Page();
            }

            // Set times from slot
            Schedule.SetTimesFromSlot();

            // Check if room is available at the specified time
            var isAvailable = await _scheduleService.IsRoomAvailableAsync(
                Schedule.RoomId,
                Schedule.DayOfWeek,
                Schedule.StartTime,
                Schedule.EndTime
            );

            if (!isAvailable)
            {
                TempData["ErrorMessage"] = "The selected room is not available at the specified time slot. Please choose a different room or time slot.";
                Classes = await _classService.GetAllAsync();
                Courses = await _courseService.GetAllCoursesAsync();
                Rooms = await _roomService.GetAllAsync();
                return Page();
            }

            await _scheduleService.CreateAsync(Schedule);
            TempData["SuccessMessage"] = "Schedule created successfully!";
            return RedirectToPage("Index");
        }
    }
}

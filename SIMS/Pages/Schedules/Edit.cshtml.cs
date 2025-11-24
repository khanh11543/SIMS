using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Schedules
{
    public class EditModel : PageModel
    {
        private readonly IScheduleService _scheduleService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IRoomService _roomService;

        public EditModel(IScheduleService scheduleService, IClassService classService, ICourseService courseService, IRoomService roomService)
        {
            _scheduleService = scheduleService;
            _classService = classService;
            _courseService = courseService;
            _roomService = roomService;
        }

        [BindProperty]
        public Schedule Schedule { get; set; } = new Schedule();

        public IEnumerable<Class> Classes { get; set; } = new List<Class>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Room> Rooms { get; set; } = new List<Room>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var schedule = await _scheduleService.GetByIdAsync(id);
            if (schedule == null)
            {
                return NotFound();
            }

            Schedule = schedule;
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

            // Check if room is available (excluding current schedule)
            var isAvailable = await _scheduleService.IsRoomAvailableAsync(
                Schedule.RoomId,
                Schedule.DayOfWeek,
                Schedule.StartTime,
                Schedule.EndTime,
                Schedule.Id
            );

            if (!isAvailable)
            {
                TempData["ErrorMessage"] = "The selected room is not available at the specified time slot. Please choose a different room or time slot.";
                Classes = await _classService.GetAllAsync();
                Courses = await _courseService.GetAllCoursesAsync();
                Rooms = await _roomService.GetAllAsync();
                return Page();
            }

            await _scheduleService.UpdateAsync(Schedule);
            TempData["SuccessMessage"] = "Schedule updated successfully!";
            return RedirectToPage("Index");
        }
    }
}

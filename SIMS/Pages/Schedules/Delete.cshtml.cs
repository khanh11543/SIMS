using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Schedules
{
    public class DeleteModel : PageModel
    {
        private readonly IScheduleService _scheduleService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IRoomService _roomService;

        public DeleteModel(IScheduleService scheduleService, IClassService classService, ICourseService courseService, IRoomService roomService)
        {
            _scheduleService = scheduleService;
            _classService = classService;
            _courseService = courseService;
            _roomService = roomService;
        }

        [BindProperty]
        public Schedule Schedule { get; set; } = new Schedule();
        public Class? Class { get; set; }
        public Course? Course { get; set; }
        public Room? Room { get; set; }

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
            Class = await _classService.GetByIdAsync(Schedule.ClassId);
            if (Class != null)
            {
                Course = await _courseService.GetCourseByIdAsync(Class.CourseId);
            }
            Room = await _roomService.GetByIdAsync(Schedule.RoomId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            await _scheduleService.DeleteAsync(Schedule.Id);
            TempData["SuccessMessage"] = "Schedule deleted successfully!";
            return RedirectToPage("Index");
        }
    }
}

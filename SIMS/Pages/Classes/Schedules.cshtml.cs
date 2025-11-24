using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Classes
{
    public class SchedulesModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly ILecturerService _lecturerService;
        private readonly IScheduleService _scheduleService;
        private readonly IRoomService _roomService;

        public SchedulesModel(
            IClassService classService, 
            ICourseService courseService, 
            ILecturerService lecturerService,
            IScheduleService scheduleService,
            IRoomService roomService)
        {
            _classService = classService;
            _courseService = courseService;
            _lecturerService = lecturerService;
            _scheduleService = scheduleService;
            _roomService = roomService;
        }

        public Class Class { get; set; } = new Class();
        public Course? Course { get; set; }
        public Lecturer? Lecturer { get; set; }
        public IEnumerable<Schedule> Schedules { get; set; } = new List<Schedule>();
        public IEnumerable<Room> Rooms { get; set; } = new List<Room>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin && userRole != UserRole.Lecturer && userRole != UserRole.Student)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var cls = await _classService.GetByIdAsync(id);
            if (cls == null)
            {
                return NotFound();
            }

            Class = cls;
            Course = await _courseService.GetCourseByIdAsync(Class.CourseId);
            
            if (Class.LecturerId.HasValue)
            {
                Lecturer = await _lecturerService.GetByIdAsync(Class.LecturerId.Value);
            }

            // Get all schedules for this class
            Schedules = await _scheduleService.GetByClassAsync(id);
            
            // Get all rooms
            Rooms = await _roomService.GetAllAsync();

            return Page();
        }
    }
}

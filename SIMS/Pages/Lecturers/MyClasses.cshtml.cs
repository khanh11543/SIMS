using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class MyClassesModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IScheduleService _scheduleService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;

        public MyClassesModel(
            ILecturerService lecturerService,
            IClassService classService,
            ICourseService courseService,
            IScheduleService scheduleService,
            IEnrollmentService enrollmentService,
            IStudentService studentService)
        {
            _lecturerService = lecturerService;
            _classService = classService;
            _courseService = courseService;
            _scheduleService = scheduleService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
        }

        public Lecturer Lecturer { get; set; } = null!;
        public IEnumerable<Class> Classes { get; set; } = new List<Class>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public Dictionary<int, int> ClassEnrollmentCounts { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, int> ClassScheduleCounts { get; set; } = new Dictionary<int, int>();

        public async Task<IActionResult> OnGetAsync()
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

            // Get lecturer info by UserId
            var allLecturers = await _lecturerService.GetAllAsync();
            Lecturer = allLecturers.FirstOrDefault(l => l.UserId == userId.Value);

            if (Lecturer == null)
            {
                TempData["ErrorMessage"] = "Lecturer profile not found.";
                return RedirectToPage("/Index");
            }

            // Get classes taught by this lecturer
            Classes = (await _classService.GetAllAsync())
                .Where(c => c.LecturerId == Lecturer.Id && c.IsActive)
                .OrderBy(c => c.ClassCode);

            // Load courses
            Courses = await _courseService.GetAllCoursesAsync();

            // Load enrollment counts and schedule counts for each class
            var allEnrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            var allSchedules = await _scheduleService.GetAllAsync();

            foreach (var cls in Classes)
            {
                ClassEnrollmentCounts[cls.Id] = allEnrollments.Count(e => e.ClassId == cls.Id);
                ClassScheduleCounts[cls.Id] = allSchedules.Count(s => s.ClassId == cls.Id && s.IsActive);
            }

            return Page();
        }
    }
}

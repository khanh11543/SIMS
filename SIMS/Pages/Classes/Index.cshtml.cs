using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Classes
{
    public class IndexModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly ILecturerService _lecturerService;

        public IndexModel(IClassService classService, ICourseService courseService, ILecturerService lecturerService)
        {
            _classService = classService;
            _courseService = courseService;
            _lecturerService = lecturerService;
        }

        public IEnumerable<Class> Classes { get; set; } = new List<Class>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Lecturer> Lecturers { get; set; } = new List<Lecturer>();

        public async Task<IActionResult> OnGetAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Classes = await _classService.GetAllAsync();
            Courses = await _courseService.GetAllCoursesAsync();
            Lecturers = await _lecturerService.GetAllAsync();
            return Page();
        }
    }
}

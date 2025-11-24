using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Courses
{
    public class IndexModel : PageModel
    {
        private readonly ICourseService _courseService;
        private readonly IFacultyService _facultyService;

        public IndexModel(ICourseService courseService, IFacultyService facultyService)
        {
            _courseService = courseService;
            _facultyService = facultyService;
        }

        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public Dictionary<int, string> FacultyNames { get; set; } = new Dictionary<int, string>();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            Courses = await _courseService.GetAllCoursesAsync();
            var faculties = await _facultyService.GetAllAsync();
            FacultyNames = faculties.ToDictionary(f => f.Id, f => f.FacultyName);
            return Page();
        }
    }
}

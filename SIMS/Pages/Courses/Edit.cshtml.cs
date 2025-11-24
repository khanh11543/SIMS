using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Courses
{
    public class EditModel : PageModel
    {
        private readonly ICourseService _courseService;
        private readonly IFacultyService _facultyService;

        public EditModel(ICourseService courseService, IFacultyService facultyService)
        {
            _courseService = courseService;
            _facultyService = facultyService;
        }

        [BindProperty]
        public Course Course { get; set; } = new Course();

        public IEnumerable<Faculty> Faculties { get; set; } = new List<Faculty>();

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            Faculties = await _facultyService.GetAllAsync();
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            Course = course;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                await _courseService.UpdateCourseAsync(Course);
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }
        }
    }
}

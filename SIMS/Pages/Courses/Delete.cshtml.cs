using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Courses
{
    public class DeleteModel : PageModel
    {
        private readonly ICourseService _courseService;
        private readonly IFacultyService _facultyService;

        public DeleteModel(ICourseService courseService, IFacultyService facultyService)
        {
            _courseService = courseService;
            _facultyService = facultyService;
        }

        public Course Course { get; set; } = new Course();
        public string FacultyName { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            Course = course;
            var faculty = await _facultyService.GetByIdAsync(course.FacultyId);
            FacultyName = faculty?.FacultyName ?? "N/A";
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                await _courseService.DeleteCourseAsync(id);
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                var course = await _courseService.GetCourseByIdAsync(id);
                if (course != null)
                {
                    Course = course;
                }
                return Page();
            }
        }
    }
}

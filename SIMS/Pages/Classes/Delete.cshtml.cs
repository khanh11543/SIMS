using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Classes
{
    public class DeleteModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly ILecturerService _lecturerService;

        public DeleteModel(IClassService classService, ICourseService courseService, ILecturerService lecturerService)
        {
            _classService = classService;
            _courseService = courseService;
            _lecturerService = lecturerService;
        }

        [BindProperty]
        public Class Class { get; set; } = new Class();
        public Course? Course { get; set; }
        public Lecturer? Lecturer { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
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
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            await _classService.DeleteAsync(Class.Id);
            TempData["SuccessMessage"] = "Class deleted successfully!";
            return RedirectToPage("Index");
        }
    }
}

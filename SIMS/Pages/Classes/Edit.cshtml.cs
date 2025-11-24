using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Classes
{
    public class EditModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly ILecturerService _lecturerService;

        public EditModel(IClassService classService, ICourseService courseService, ILecturerService lecturerService)
        {
            _classService = classService;
            _courseService = courseService;
            _lecturerService = lecturerService;
        }

        [BindProperty]
        public Class Class { get; set; } = new Class();

        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Lecturer> Lecturers { get; set; } = new List<Lecturer>();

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
            Courses = await _courseService.GetAllCoursesAsync();
            Lecturers = await _lecturerService.GetAllAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Handle nullable LecturerId - if 0 or negative, set to null
            if (Class.LecturerId.HasValue && Class.LecturerId.Value <= 0)
            {
                Class.LecturerId = null;
            }

            if (!ModelState.IsValid)
            {
                Courses = await _courseService.GetAllCoursesAsync();
                Lecturers = await _lecturerService.GetAllAsync();
                return Page();
            }

            // Validate max students >= current students
            if (Class.MaxStudents < Class.CurrentStudents)
            {
                ModelState.AddModelError("Class.MaxStudents", $"Maximum students cannot be less than current enrolled students ({Class.CurrentStudents}).");
                Courses = await _courseService.GetAllCoursesAsync();
                Lecturers = await _lecturerService.GetAllAsync();
                return Page();
            }

            await _classService.UpdateAsync(Class);
            TempData["SuccessMessage"] = "Class updated successfully!";
            return RedirectToPage("Index");
        }
    }
}

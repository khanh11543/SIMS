using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Classes
{
    public class CreateModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly ILecturerService _lecturerService;

        public CreateModel(IClassService classService, ICourseService courseService, ILecturerService lecturerService)
        {
            _classService = classService;
            _courseService = courseService;
            _lecturerService = lecturerService;
        }

        [BindProperty]
        public Class Class { get; set; } = new Class { IsActive = true, MaxStudents = 40, Year = DateTime.Now.Year };

        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Lecturer> Lecturers { get; set; } = new List<Lecturer>();

        public async Task<IActionResult> OnGetAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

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

            // Check if class code already exists
            var existingClass = await _classService.GetByCodeAsync(Class.ClassCode);
            if (existingClass != null)
            {
                ModelState.AddModelError("Class.ClassCode", "Class code already exists.");
                Courses = await _courseService.GetAllCoursesAsync();
                Lecturers = await _lecturerService.GetAllAsync();
                return Page();
            }

            await _classService.CreateAsync(Class);
            TempData["SuccessMessage"] = "Class created successfully!";
            return RedirectToPage("Index");
        }
    }
}

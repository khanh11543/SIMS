using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Lecturers
{
    public class MyProfileModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IFacultyService _facultyService;
        private readonly ICourseService _courseService;

        public MyProfileModel(ILecturerService lecturerService, IFacultyService facultyService, ICourseService courseService)
        {
            _lecturerService = lecturerService;
            _facultyService = facultyService;
            _courseService = courseService;
        }

        public Lecturer? Lecturer { get; set; }
        public Faculty? Faculty { get; set; }
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null || currentUser.Role != Models.Enums.UserRole.Lecturer)
            {
                return RedirectToPage("/Account/Login");
            }

            Lecturer = await _lecturerService.GetByEmailAsync(currentUser.Email);
            if (Lecturer == null)
            {
                TempData["ErrorMessage"] = "Lecturer profile not found.";
                return RedirectToPage("/Index");
            }

            Faculty = await _facultyService.GetByIdAsync(Lecturer.FacultyId);
            
            var allCourses = await _courseService.GetAllCoursesAsync();
            Courses = allCourses.Where(c => c.FacultyId == Lecturer.FacultyId);

            return Page();
        }
    }
}

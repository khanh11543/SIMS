using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Faculties
{
    public class MyFacultyModel : PageModel
    {
        private readonly IFacultyService _facultyService;
        private readonly ILecturerService _lecturerService;
        private readonly ICourseService _courseService;

        public MyFacultyModel(IFacultyService facultyService, ILecturerService lecturerService, ICourseService courseService)
        {
            _facultyService = facultyService;
            _lecturerService = lecturerService;
            _courseService = courseService;
        }

        public Faculty? Faculty { get; set; }
        public IEnumerable<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null || currentUser.Role != Models.Enums.UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/Login");
            }

            // Find faculty by dean's email
            var faculties = await _facultyService.GetAllAsync();
            Faculty = faculties.FirstOrDefault(f => f.Email == currentUser.Email);

            if (Faculty == null)
            {
                TempData["ErrorMessage"] = "Faculty not found.";
                return RedirectToPage("/Index");
            }

            Lecturers = await _lecturerService.GetByFacultyAsync(Faculty.Id);
            
            var allCourses = await _courseService.GetAllCoursesAsync();
            Courses = allCourses.Where(c => c.FacultyId == Faculty.Id);

            return Page();
        }
    }
}

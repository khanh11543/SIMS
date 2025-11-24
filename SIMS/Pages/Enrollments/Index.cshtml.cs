using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Enrollments
{
    public class IndexModel : PageModel
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IClassService _classService;

        public IndexModel(IEnrollmentService enrollmentService, IStudentService studentService, ICourseService courseService, IClassService classService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _courseService = courseService;
            _classService = classService;
        }

        public List<EnrollmentViewModel> Enrollments { get; set; } = new List<EnrollmentViewModel>();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            var students = await _studentService.GetAllStudentsAsync();
            var courses = await _courseService.GetAllCoursesAsync();
            var classes = await _classService.GetAllAsync();

            Enrollments = enrollments.Select(e => new EnrollmentViewModel
            {
                Enrollment = e,
                StudentName = students.FirstOrDefault(s => s.Id == e.StudentId)?.FullName ?? "Unknown",
                CourseName = courses.FirstOrDefault(c => c.Id == e.CourseId)?.CourseName ?? "Unknown",
                ClassName = classes.FirstOrDefault(c => c.Id == e.ClassId)?.ClassName ?? "Unknown"
            }).ToList();

            return Page();
        }
    }

    public class EnrollmentViewModel
    {
        public Enrollment Enrollment { get; set; } = new Enrollment();
        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
    }
}

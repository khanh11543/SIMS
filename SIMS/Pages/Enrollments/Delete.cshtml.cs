using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Enrollments
{
    public class DeleteModel : PageModel
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;

        public DeleteModel(IEnrollmentService enrollmentService, IStudentService studentService, ICourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _courseService = courseService;
        }

        public Enrollment Enrollment { get; set; } = new Enrollment();
        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }

            Enrollment = enrollment;

            var student = await _studentService.GetStudentByIdAsync(enrollment.StudentId);
            var course = await _courseService.GetCourseByIdAsync(enrollment.CourseId);

            StudentName = student?.FullName ?? "Unknown";
            CourseName = course?.CourseName ?? "Unknown";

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
                await _enrollmentService.DeleteEnrollmentAsync(id);
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                if (enrollment != null)
                {
                    Enrollment = enrollment;
                }
                return Page();
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Enrollments
{
    public class EditModel : PageModel
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IClassService _classService;

        public EditModel(
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            ICourseService courseService,
            IClassService classService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _courseService = courseService;
            _classService = classService;
        }

        [BindProperty]
        public Enrollment Enrollment { get; set; } = new Enrollment();

        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public SelectList Classes { get; set; } = new SelectList(new List<Class>(), "Id", "ClassName");
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            if (id == null)
            {
                return NotFound();
            }

            var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id.Value);
            if (enrollment == null)
            {
                return NotFound();
            }

            Enrollment = enrollment;

            // Load student and course names
            var student = await _studentService.GetStudentByIdAsync(enrollment.StudentId);
            var course = await _courseService.GetCourseByIdAsync(enrollment.CourseId);

            StudentName = student?.FullName ?? "Unknown Student";
            CourseName = course?.CourseName ?? "Unknown Course";

            // Load classes for the selected course
            var allClasses = await _classService.GetAllAsync();
            var courseClasses = allClasses.Where(c => c.CourseId == enrollment.CourseId).ToList();
            Classes = new SelectList(courseClasses, "Id", "ClassName", enrollment.ClassId);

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
                // Reload data if validation fails
                var student = await _studentService.GetStudentByIdAsync(Enrollment.StudentId);
                var course = await _courseService.GetCourseByIdAsync(Enrollment.CourseId);
                StudentName = student?.FullName ?? "Unknown Student";
                CourseName = course?.CourseName ?? "Unknown Course";

                var allClasses = await _classService.GetAllAsync();
                var courseClasses = allClasses.Where(c => c.CourseId == Enrollment.CourseId).ToList();
                Classes = new SelectList(courseClasses, "Id", "ClassName", Enrollment.ClassId);

                return Page();
            }

            try
            {
                await _enrollmentService.UpdateEnrollmentAsync(Enrollment);
                TempData["SuccessMessage"] = "Enrollment updated successfully!";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error updating enrollment: {ex.Message}";

                // Reload data
                var student = await _studentService.GetStudentByIdAsync(Enrollment.StudentId);
                var course = await _courseService.GetCourseByIdAsync(Enrollment.CourseId);
                StudentName = student?.FullName ?? "Unknown Student";
                CourseName = course?.CourseName ?? "Unknown Course";

                var allClasses = await _classService.GetAllAsync();
                var courseClasses = allClasses.Where(c => c.CourseId == Enrollment.CourseId).ToList();
                Classes = new SelectList(courseClasses, "Id", "ClassName", Enrollment.ClassId);

                return Page();
            }
        }
    }
}

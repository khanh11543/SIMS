using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Enrollments
{
    public class CreateModel : PageModel
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IClassService _classService;

        public CreateModel(IEnrollmentService enrollmentService, IStudentService studentService, ICourseService courseService, IClassService classService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _courseService = courseService;
            _classService = classService;
        }

        [BindProperty]
        public Enrollment Enrollment { get; set; } = new Enrollment();

        [BindProperty]
        public List<int> SelectedStudentIds { get; set; } = new List<int>();

        public SelectList Students { get; set; } = new SelectList(new List<Student>(), "Id", "FullName");
        public SelectList Courses { get; set; } = new SelectList(new List<Course>(), "Id", "CourseName");
        public SelectList Classes { get; set; } = new SelectList(new List<Class>(), "Id", "ClassName");

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadSelectListsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            if (SelectedStudentIds == null || SelectedStudentIds.Count == 0)
            {
                ErrorMessage = "Please select at least one student.";
                await LoadSelectListsAsync();
                return Page();
            }

            int successCount = 0;
            int failCount = 0;
            var errors = new List<string>();

            try
            {
                foreach (var studentId in SelectedStudentIds)
                {
                    try
                    {
                        var enrollment = new Enrollment
                        {
                            StudentId = studentId,
                            CourseId = Enrollment.CourseId,
                            ClassId = Enrollment.ClassId,
                            Semester = Enrollment.Semester,
                            Year = Enrollment.Year
                        };
                        await _enrollmentService.CreateEnrollmentAsync(enrollment);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        var student = (await _studentService.GetAllStudentsAsync()).FirstOrDefault(s => s.Id == studentId);
                        errors.Add($"{student?.FullName ?? $"Student {studentId}"}: {ex.Message}");
                    }
                }

                if (successCount > 0)
                {
                    TempData["SuccessMessage"] = $"Successfully enrolled {successCount} student(s).";
                }
                if (failCount > 0)
                {
                    TempData["ErrorMessage"] = $"Failed to enroll {failCount} student(s): " + string.Join("; ", errors);
                }

                if (successCount > 0)
                {
                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }

            await LoadSelectListsAsync();
            return Page();
        }

        private async Task LoadSelectListsAsync()
        {
            var students = await _studentService.GetAllStudentsAsync();
            var courses = await _courseService.GetAvailableCoursesAsync();
            var classes = await _classService.GetAvailableClassesAsync();

            Students = new SelectList(students, "Id", "FullName");
            Courses = new SelectList(courses, "Id", "CourseName");
            Classes = new SelectList(classes, "Id", "ClassName");
        }
    }
}

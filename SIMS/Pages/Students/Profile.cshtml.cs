using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Students
{
    public class ProfileModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;
        private readonly IClassService _classService;
        private readonly ILecturerService _lecturerService;
        private readonly IGradeService _gradeService;

        public ProfileModel(
            IStudentService studentService,
            IEnrollmentService enrollmentService,
            ICourseService courseService,
            IClassService classService,
            ILecturerService lecturerService,
            IGradeService gradeService)
        {
            _studentService = studentService;
            _enrollmentService = enrollmentService;
            _courseService = courseService;
            _classService = classService;
            _lecturerService = lecturerService;
            _gradeService = gradeService;
        }

        public Student? Student { get; set; }
        public List<EnrollmentViewModel> Enrollments { get; set; } = new List<EnrollmentViewModel>();
        public double CalculatedGPA { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            Student = await _studentService.GetStudentByUserIdAsync(userId.Value);
            if (Student == null)
            {
                TempData["ErrorMessage"] = "Student profile not found.";
                return Page();
            }

            var enrollments = await _enrollmentService.GetEnrollmentsByStudentIdAsync(Student.Id);
            foreach (var enrollment in enrollments)
            {
                var course = await _courseService.GetCourseByIdAsync(enrollment.CourseId);
                var @class = await _classService.GetByIdAsync(enrollment.ClassId);
                var lecturer = @class != null && @class.LecturerId.HasValue ? await _lecturerService.GetByIdAsync(@class.LecturerId.Value) : null;

                if (course != null && @class != null)
                {
                    Enrollments.Add(new EnrollmentViewModel
                    {
                        Enrollment = enrollment,
                        CourseCode = course.CourseCode,
                        CourseName = course.CourseName,
                        ClassCode = @class.ClassCode,
                        ClassName = @class.ClassName,
                        LecturerName = lecturer?.FullName ?? "N/A"
                    });
                }
            }

            // Calculate GPA from grades
            var allGrades = await _gradeService.GetByStudentIdAsync(Student.Id);
            var gradesWithScores = allGrades.Where(g => g.TotalScore.HasValue).ToList();
            if (gradesWithScores.Any())
            {
                CalculatedGPA = gradesWithScores.Average(g => g.TotalScore!.Value);
            }
            else
            {
                CalculatedGPA = 0;
            }

            return Page();
        }

        public class EnrollmentViewModel
        {
            public Enrollment Enrollment { get; set; } = null!;
            public string CourseCode { get; set; } = string.Empty;
            public string CourseName { get; set; } = string.Empty;
            public string ClassCode { get; set; } = string.Empty;
            public string ClassName { get; set; } = string.Empty;
            public string LecturerName { get; set; } = string.Empty;
        }
    }
}

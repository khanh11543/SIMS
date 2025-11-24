using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Students
{
    public class MyGradesModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IGradeService _gradeService;

        public MyGradesModel(
            IStudentService studentService,
            IEnrollmentService enrollmentService,
            IClassService classService,
            ICourseService courseService,
            IGradeService gradeService)
        {
            _studentService = studentService;
            _enrollmentService = enrollmentService;
            _classService = classService;
            _courseService = courseService;
            _gradeService = gradeService;
        }

        public Student Student { get; set; } = new Student();
        public List<CourseGradeInfo> CourseGrades { get; set; } = new List<CourseGradeInfo>();
        public double OverallGPA { get; set; }

        public class CourseGradeInfo
        {
            public Course Course { get; set; } = new Course();
            public Class Class { get; set; } = new Class();
            public Enrollment Enrollment { get; set; } = new Enrollment();
            public Grade? Grade { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            var userRole = SessionHelper.GetUserRole(HttpContext);

            if (userId == null || userRole != UserRole.Student)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var student = await _studentService.GetStudentByUserIdAsync(userId.Value);
            if (student == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Student = student;

            // Get all enrollments for this student
            var enrollments = await _enrollmentService.GetEnrollmentsByStudentIdAsync(student.Id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();

            double totalGradePoints = 0;
            int gradedCourseCount = 0;

            foreach (var enrollment in activeEnrollments)
            {
                var classInfo = await _classService.GetByIdAsync(enrollment.ClassId);
                if (classInfo != null)
                {
                    var course = await _courseService.GetCourseByIdAsync(classInfo.CourseId);
                    var grade = await _gradeService.GetByEnrollmentIdAsync(enrollment.Id);

                    if (course != null)
                    {
                        CourseGrades.Add(new CourseGradeInfo
                        {
                            Course = course,
                            Class = classInfo,
                            Enrollment = enrollment,
                            Grade = grade
                        });

                        // Calculate GPA
                        if (grade?.TotalScore.HasValue == true)
                        {
                            totalGradePoints += grade.TotalScore.Value;
                            gradedCourseCount++;
                        }
                    }
                }
            }

            // Calculate overall GPA
            if (gradedCourseCount > 0)
            {
                OverallGPA = totalGradePoints / gradedCourseCount;
            }

            // Sort by course code
            CourseGrades = CourseGrades.OrderBy(c => c.Course.CourseCode).ToList();

            return Page();
        }
    }
}

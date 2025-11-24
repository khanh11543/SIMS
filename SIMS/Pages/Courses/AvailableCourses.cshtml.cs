using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Courses
{
    public class AvailableCoursesModel : PageModel
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;

        public AvailableCoursesModel(ICourseService courseService, IEnrollmentService enrollmentService, IStudentService studentService, IFacultyService facultyService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _facultyService = facultyService;
        }

        public List<CourseViewModel> AvailableCourses { get; set; } = new List<CourseViewModel>();
        public Student? CurrentStudent { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (currentUser.Role != UserRole.Student)
            {
                return RedirectToPage("/Courses/Index");
            }

            // Find current student
            var allStudents = await _studentService.GetAllStudentsAsync();
            CurrentStudent = allStudents.FirstOrDefault(s => s.Email == currentUser.Email);

            if (CurrentStudent == null)
            {
                TempData["ErrorMessage"] = "Student profile not found.";
                return Page();
            }

            // Get available courses
            var courses = await _courseService.GetAvailableCoursesAsync();
            var studentEnrollments = await _enrollmentService.GetEnrollmentsByStudentIdAsync(CurrentStudent.Id);
            var faculties = await _facultyService.GetAllAsync();
            var facultyDict = faculties.ToDictionary(f => f.Id, f => f.FacultyName);

            AvailableCourses = courses.Select(c => new CourseViewModel
            {
                Course = c,
                IsEnrolled = studentEnrollments.Any(e => e.CourseId == c.Id && e.Status == EnrollmentStatus.Active),
                FacultyName = facultyDict.ContainsKey(c.FacultyId) ? facultyDict[c.FacultyId] : "N/A"
            }).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostEnrollAsync(int courseId)
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null || currentUser.Role != UserRole.Student)
            {
                return RedirectToPage("/Account/Login");
            }

            var allStudents = await _studentService.GetAllStudentsAsync();
            var student = allStudents.FirstOrDefault(s => s.Email == currentUser.Email);

            if (student == null)
            {
                TempData["ErrorMessage"] = "Student profile not found.";
                return RedirectToPage();
            }

            try
            {
                await _enrollmentService.CreateEnrollmentAsync(new Enrollment
                {
                    StudentId = student.Id,
                    CourseId = courseId,
                    Semester = "Spring",
                    Year = DateTime.Now.Year
                });

                TempData["SuccessMessage"] = "Successfully enrolled in the course!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToPage();
        }
    }

    public class CourseViewModel
    {
        public Course Course { get; set; } = new Course();
        public bool IsEnrolled { get; set; }
        public string FacultyName { get; set; } = string.Empty;
    }
}

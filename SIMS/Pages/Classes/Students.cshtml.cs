using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Classes
{
    public class StudentsModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly ILecturerService _lecturerService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;

        public StudentsModel(
            IClassService classService, 
            ICourseService courseService, 
            ILecturerService lecturerService,
            IEnrollmentService enrollmentService,
            IStudentService studentService)
        {
            _classService = classService;
            _courseService = courseService;
            _lecturerService = lecturerService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
        }

        public Class Class { get; set; } = new Class();
        public Course? Course { get; set; }
        public Lecturer? Lecturer { get; set; }
        public List<StudentEnrollmentViewModel> Students { get; set; } = new List<StudentEnrollmentViewModel>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin && userRole != UserRole.Lecturer)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var cls = await _classService.GetByIdAsync(id);
            if (cls == null)
            {
                return NotFound();
            }

            Class = cls;
            Course = await _courseService.GetCourseByIdAsync(Class.CourseId);
            
            if (Class.LecturerId.HasValue)
            {
                Lecturer = await _lecturerService.GetByIdAsync(Class.LecturerId.Value);
            }

            // Get all enrollments for this class
            var allEnrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            var classEnrollments = allEnrollments.Where(e => e.ClassId == id).ToList();

            // Get all students
            var allStudents = await _studentService.GetAllStudentsAsync();

            // Build view model
            Students = classEnrollments.Select(e => new StudentEnrollmentViewModel
            {
                Enrollment = e,
                Student = allStudents.FirstOrDefault(s => s.Id == e.StudentId) ?? new Student()
            }).OrderBy(s => s.Student.FullName).ToList();

            return Page();
        }
    }

    public class StudentEnrollmentViewModel
    {
        public Enrollment Enrollment { get; set; } = new Enrollment();
        public Student Student { get; set; } = new Student();
    }
}

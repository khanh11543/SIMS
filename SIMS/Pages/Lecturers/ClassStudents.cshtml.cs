using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class ClassStudentsModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;

        public ClassStudentsModel(
            ILecturerService lecturerService,
            IClassService classService,
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            IStudentService studentService)
        {
            _lecturerService = lecturerService;
            _classService = classService;
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
        }

        public Class Class { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public IEnumerable<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public IEnumerable<Student> Students { get; set; } = new List<Student>();

        [BindProperty]
        public List<GradeInput> Grades { get; set; } = new List<GradeInput>();

        public class GradeInput
        {
            public int EnrollmentId { get; set; }
            public int StudentId { get; set; }
            public string StudentName { get; set; } = string.Empty;
            public double? Grade { get; set; }
            public EnrollmentStatus Status { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Lecturer)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Get lecturer info
            var allLecturers = await _lecturerService.GetAllAsync();
            var lecturer = allLecturers.FirstOrDefault(l => l.UserId == userId.Value);

            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Get class
            Class = await _classService.GetByIdAsync(id);
            if (Class == null)
            {
                return NotFound();
            }

            // Verify lecturer teaches this class
            if (Class.LecturerId != lecturer.Id)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Load course
            var courseEntity = await _courseService.GetCourseByIdAsync(Class.CourseId);
            if (courseEntity != null)
            {
                Course = courseEntity;
            }

            // Load enrollments for this class
            var allEnrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            Enrollments = allEnrollments
                .Where(e => e.ClassId == id)
                .OrderBy(e => e.EnrollmentDate);

            // Load students
            Students = await _studentService.GetAllStudentsAsync();

            // Prepare grade inputs
            foreach (var enrollment in Enrollments)
            {
                var student = Students.FirstOrDefault(s => s.Id == enrollment.StudentId);
                if (student != null)
                {
                    Grades.Add(new GradeInput
                    {
                        EnrollmentId = enrollment.Id,
                        StudentId = student.Id,
                        StudentName = student.FullName,
                        Grade = enrollment.Grade,
                        Status = enrollment.Status
                    });
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Lecturer)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Get lecturer info
            var allLecturers = await _lecturerService.GetAllAsync();
            var lecturer = allLecturers.FirstOrDefault(l => l.UserId == userId.Value);

            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Get class
            var classEntity = await _classService.GetByIdAsync(id);
            if (classEntity == null)
            {
                return NotFound();
            }
            Class = classEntity;

            // Verify lecturer teaches this class
            if (Class.LecturerId != lecturer.Id)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Update grades and recalculate GPA for each student
            var updatedStudentIds = new HashSet<int>();
            
            foreach (var gradeInput in Grades)
            {
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(gradeInput.EnrollmentId);
                if (enrollment != null && enrollment.ClassId == id)
                {
                    enrollment.Grade = gradeInput.Grade;
                    enrollment.Status = gradeInput.Status;
                    await _enrollmentService.UpdateEnrollmentAsync(enrollment);
                    updatedStudentIds.Add(enrollment.StudentId);
                }
            }

            // Recalculate GPA for affected students
            foreach (var studentId in updatedStudentIds)
            {
                await RecalculateStudentGPA(studentId);
            }

            TempData["SuccessMessage"] = "Grades updated successfully and GPA recalculated.";
            return RedirectToPage(new { id = id });
        }

        private async Task RecalculateStudentGPA(int studentId)
        {
            // Get all enrollments for the student
            var allEnrollments = await _enrollmentService.GetEnrollmentsByStudentIdAsync(studentId);
            
            // Get only completed enrollments with grades
            var completedEnrollments = allEnrollments
                .Where(e => e.Status == EnrollmentStatus.Completed && e.Grade.HasValue)
                .ToList();

            if (completedEnrollments.Any())
            {
                // Calculate average GPA
                var averageGrade = completedEnrollments.Average(e => e.Grade!.Value);
                
                // Update student's GPA
                var student = await _studentService.GetStudentByIdAsync(studentId);
                if (student != null)
                {
                    student.GPA = averageGrade;
                    await _studentService.UpdateStudentAsync(student);
                }
            }
        }
    }
}

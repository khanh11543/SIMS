using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class ClassGradesModel : PageModel
    {
        private readonly IClassService _classService;
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly IGradeService _gradeService;
        private readonly ILecturerService _lecturerService;

        public ClassGradesModel(
            IClassService classService,
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            IGradeService gradeService,
            ILecturerService lecturerService)
        {
            _classService = classService;
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _gradeService = gradeService;
            _lecturerService = lecturerService;
        }

        public Class Class { get; set; } = new Class();
        public Course Course { get; set; } = new Course();
        public List<StudentGradeRecord> StudentGrades { get; set; } = new List<StudentGradeRecord>();
        public GradeWeights DefaultWeights { get; set; } = new GradeWeights();

        [BindProperty]
        public List<GradeInput> GradeInputs { get; set; } = new List<GradeInput>();

        public class StudentGradeRecord
        {
            public Student Student { get; set; } = new Student();
            public Enrollment Enrollment { get; set; } = new Enrollment();
            public Grade? Grade { get; set; }
        }

        public class GradeInput
        {
            public int EnrollmentId { get; set; }
            public int StudentId { get; set; }
            public double? AttendanceScore { get; set; }
            public double? RegularScore { get; set; }
            public double? MidtermScore { get; set; }
            public double? FinalScore { get; set; }
        }

        public class GradeWeights
        {
            public double AttendanceWeight { get; set; } = 10;
            public double RegularWeight { get; set; } = 20;
            public double MidtermWeight { get; set; } = 30;
            public double FinalWeight { get; set; } = 40;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            var userRole = SessionHelper.GetUserRole(HttpContext);

            if (userId == null || userRole != UserRole.Lecturer)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var lecturer = await _lecturerService.GetByUserIdAsync(userId.Value);
            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Class = await _classService.GetByIdAsync(id);
            if (Class == null || Class.LecturerId != lecturer.Id)
            {
                TempData["ErrorMessage"] = "Class not found or you don't have access to this class.";
                return RedirectToPage("MyClasses");
            }

            Course = await _courseService.GetCourseByIdAsync(Class.CourseId);

            // Get all enrollments and grades
            var enrollments = await _enrollmentService.GetEnrollmentsByClassIdAsync(id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();
            var classGrades = await _gradeService.GetByClassIdAsync(id);

            foreach (var enrollment in activeEnrollments)
            {
                var student = await _studentService.GetStudentByIdAsync(enrollment.StudentId);
                if (student != null)
                {
                    var grade = classGrades.FirstOrDefault(g => g.EnrollmentId == enrollment.Id);
                    
                    StudentGrades.Add(new StudentGradeRecord
                    {
                        Student = student,
                        Enrollment = enrollment,
                        Grade = grade
                    });
                }
            }

            StudentGrades = StudentGrades.OrderBy(s => s.Student.StudentCode).ToList();

            return Page();
        }

        public async Task<IActionResult> OnGetAutoCalculateAttendanceAsync(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var lecturer = await _lecturerService.GetByUserIdAsync(userId.Value);
            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Class = await _classService.GetByIdAsync(id);
            if (Class == null || Class.LecturerId != lecturer.Id)
            {
                TempData["ErrorMessage"] = "Unauthorized access.";
                return RedirectToPage("MyClasses");
            }

            // Auto-calculate attendance scores for all students
            var enrollments = await _enrollmentService.GetEnrollmentsByClassIdAsync(id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();
            int updatedCount = 0;

            foreach (var enrollment in activeEnrollments)
            {
                var attendanceScore = await _gradeService.CalculateAttendanceScoreAsync(enrollment.Id);
                var existingGrade = await _gradeService.GetByEnrollmentIdAsync(enrollment.Id);

                if (existingGrade != null)
                {
                    existingGrade.AttendanceScore = attendanceScore;
                    existingGrade.UpdatedBy = userId.Value;
                    await _gradeService.UpdateAsync(existingGrade);
                }
                else
                {
                    var newGrade = new Grade
                    {
                        EnrollmentId = enrollment.Id,
                        StudentId = enrollment.StudentId,
                        ClassId = id,
                        AttendanceScore = attendanceScore,
                        UpdatedBy = userId.Value
                    };
                    await _gradeService.CreateAsync(newGrade);
                }
                updatedCount++;
            }

            TempData["SuccessMessage"] = $"Attendance scores calculated and updated for {updatedCount} students.";
            return RedirectToPage("ClassGrades", new { id = id });
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var lecturer = await _lecturerService.GetByUserIdAsync(userId.Value);
            if (lecturer == null)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Class = await _classService.GetByIdAsync(id);
            if (Class == null || Class.LecturerId != lecturer.Id)
            {
                TempData["ErrorMessage"] = "Unauthorized access.";
                return RedirectToPage("MyClasses");
            }

            // Save all grades
            int savedCount = 0;
            foreach (var input in GradeInputs)
            {
                var grade = new Grade
                {
                    EnrollmentId = input.EnrollmentId,
                    StudentId = input.StudentId,
                    ClassId = id,
                    AttendanceScore = input.AttendanceScore,
                    RegularScore = input.RegularScore,
                    MidtermScore = input.MidtermScore,
                    FinalScore = input.FinalScore,
                    UpdatedBy = userId.Value
                };

                await _gradeService.CreateOrUpdateAsync(grade);
                savedCount++;
            }

            TempData["SuccessMessage"] = $"Grades saved successfully for {savedCount} students.";
            return RedirectToPage("ClassGrades", new { id = id });
        }
    }
}

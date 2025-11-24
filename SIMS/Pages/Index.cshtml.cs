using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models.Enums;

namespace SIMS.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ILecturerService _lecturerService;
        private readonly IClassService _classService;
        private readonly IGradeService _gradeService;

        public IndexModel(
            ILogger<IndexModel> logger,
            IStudentService studentService,
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            ILecturerService lecturerService,
            IClassService classService,
            IGradeService gradeService)
        {
            _logger = logger;
            _studentService = studentService;
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _lecturerService = lecturerService;
            _classService = classService;
            _gradeService = gradeService;
        }

        // Statistics properties
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalLecturers { get; set; }
        public int TotalClasses { get; set; }
        public int ActiveEnrollments { get; set; }
        public List<TopStudentViewModel> TopStudents { get; set; } = new List<TopStudentViewModel>();
        
        [BindProperty(SupportsGet = true)]
        public string? SelectedSemester { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int? SelectedYear { get; set; }
        
        public List<string> AvailableSemesters { get; set; } = new List<string> { "Fall", "Spring", "Summer" };
        public List<int> AvailableYears { get; set; } = new List<int>();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            
            // Load statistics for Admin only
            if (currentUser?.Role == UserRole.Admin)
            {
                var students = await _studentService.GetAllStudentsAsync();
                var courses = await _courseService.GetAllCoursesAsync();
                var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
                var lecturers = await _lecturerService.GetAllAsync();
                var classes = await _classService.GetAllAsync();

                TotalStudents = students.Count();
                TotalCourses = courses.Count();
                TotalEnrollments = enrollments.Count();
                TotalLecturers = lecturers.Count();
                TotalClasses = classes.Count();
                ActiveEnrollments = enrollments.Count(e => e.Status == EnrollmentStatus.Active);
                
                // Get available years from enrollments
                AvailableYears = enrollments
                    .Select(e => e.Year)
                    .Distinct()
                    .OrderByDescending(y => y)
                    .ToList();

                // Get top 5 students by GPA (filtered by semester/year if selected)
                var studentGPAs = new List<(Models.Student student, double gpa)>();
                foreach (var student in students)
                {
                    // Get enrollments for this student
                    var studentEnrollments = enrollments
                        .Where(e => e.StudentId == student.Id)
                        .ToList();
                    
                    // Apply semester/year filter if selected
                    if (!string.IsNullOrEmpty(SelectedSemester))
                    {
                        studentEnrollments = studentEnrollments.Where(e => e.Semester == SelectedSemester).ToList();
                    }
                    if (SelectedYear.HasValue)
                    {
                        studentEnrollments = studentEnrollments.Where(e => e.Year == SelectedYear.Value).ToList();
                    }
                    
                    if (!studentEnrollments.Any())
                        continue;
                    
                    // Get grades only for filtered enrollments
                    var enrollmentIds = studentEnrollments.Select(e => e.Id).ToList();
                    var grades = await _gradeService.GetByStudentIdAsync(student.Id);
                    var filteredGrades = grades
                        .Where(g => enrollmentIds.Contains(g.EnrollmentId) && g.TotalScore.HasValue)
                        .ToList();
                    
                    if (filteredGrades.Any())
                    {
                        var gpa = filteredGrades.Average(g => g.TotalScore!.Value);
                        studentGPAs.Add((student, gpa));
                    }
                }

                TopStudents = studentGPAs
                    .OrderByDescending(x => x.gpa)
                    .Take(5)
                    .Select((x, index) => new TopStudentViewModel
                    {
                        Rank = index + 1,
                        StudentCode = x.student.StudentCode,
                        FullName = x.student.FullName,
                        Major = x.student.Major,
                        GPA = x.gpa
                    })
                    .ToList();
            }

            return Page();
        }

        public class TopStudentViewModel
        {
            public int Rank { get; set; }
            public string StudentCode { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Major { get; set; } = string.Empty;
            public double GPA { get; set; }
        }
    }
}

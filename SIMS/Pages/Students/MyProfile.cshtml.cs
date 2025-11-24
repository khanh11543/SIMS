using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Students
{
    public class MyProfileModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;
        private readonly IClassService _classService;
        private readonly ILecturerService _lecturerService;
        private readonly IScheduleService _scheduleService;
        private readonly IRoomService _roomService;
        private readonly IGradeService _gradeService;

        public MyProfileModel(
            IStudentService studentService, 
            IEnrollmentService enrollmentService, 
            ICourseService courseService,
            IClassService classService,
            ILecturerService lecturerService,
            IScheduleService scheduleService,
            IRoomService roomService,
            IGradeService gradeService)
        {
            _studentService = studentService;
            _enrollmentService = enrollmentService;
            _courseService = courseService;
            _classService = classService;
            _lecturerService = lecturerService;
            _scheduleService = scheduleService;
            _roomService = roomService;
            _gradeService = gradeService;
        }

        public Student? Student { get; set; }
        public List<EnrollmentViewModel> Enrollments { get; set; } = new List<EnrollmentViewModel>();
        public List<Schedule> MySchedules { get; set; } = new List<Schedule>();
        public IEnumerable<Room> Rooms { get; set; } = new List<Room>();
        public DateTime CurrentWeekStart { get; set; }
        public DateTime CurrentWeekEnd { get; set; }

        public async Task<IActionResult> OnGetAsync(DateTime? weekStart)
        {
            // Redirect to the new Profile page
            return RedirectToPage("Profile");
        }
    }

    public class EnrollmentViewModel
    {
        public Enrollment Enrollment { get; set; } = new Enrollment();
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string LecturerName { get; set; } = string.Empty;
        public Grade? Grade { get; set; }
    }
}

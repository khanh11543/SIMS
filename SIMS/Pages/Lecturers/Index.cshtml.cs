using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Lecturers
{
    public class IndexModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IFacultyService _facultyService;

        public IndexModel(ILecturerService lecturerService, IFacultyService facultyService)
        {
            _lecturerService = lecturerService;
            _facultyService = facultyService;
        }

        public IEnumerable<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
        public Dictionary<int, string> FacultyNames { get; set; } = new Dictionary<int, string>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null || (currentUser.Role != Models.Enums.UserRole.Admin && currentUser.Role != Models.Enums.UserRole.FacultyAdmin))
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Lecturers = await _lecturerService.GetAllAsync();
            
            var faculties = await _facultyService.GetAllAsync();
            foreach (var faculty in faculties)
            {
                FacultyNames[faculty.Id] = faculty.FacultyName;
            }

            // If FacultyAdmin, filter to only their faculty
            if (currentUser.Role == Models.Enums.UserRole.FacultyAdmin)
            {
                var userFaculty = faculties.FirstOrDefault(f => f.Email == currentUser.Email);
                if (userFaculty != null)
                {
                    Lecturers = Lecturers.Where(l => l.FacultyId == userFaculty.Id);
                }
            }

            return Page();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class DetailsModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IFacultyService _facultyService;

        public DetailsModel(ILecturerService lecturerService, IFacultyService facultyService)
        {
            _lecturerService = lecturerService;
            _facultyService = facultyService;
        }

        public Lecturer Lecturer { get; set; } = new Lecturer();
        public Faculty? Faculty { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var lecturer = await _lecturerService.GetByIdAsync(id);
            if (lecturer == null)
            {
                return NotFound();
            }

            Lecturer = lecturer;
            Faculty = await _facultyService.GetByIdAsync(lecturer.FacultyId);
            return Page();
        }
    }
}

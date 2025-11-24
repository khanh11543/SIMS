using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class DeleteModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IClassService _classService;
        private readonly IFacultyService _facultyService;

        public DeleteModel(ILecturerService lecturerService, IClassService classService, IFacultyService facultyService)
        {
            _lecturerService = lecturerService;
            _classService = classService;
            _facultyService = facultyService;
        }

        [BindProperty]
        public Lecturer Lecturer { get; set; } = new Lecturer();
        public Faculty? Faculty { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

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

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Check if lecturer has classes
            var classes = await _classService.GetByLecturerAsync(Lecturer.Id);
            if (classes.Any())
            {
                ErrorMessage = $"Cannot delete this lecturer. They are assigned to {classes.Count()} class(es).";
                Faculty = await _facultyService.GetByIdAsync(Lecturer.FacultyId);
                return Page();
            }

            await _lecturerService.DeleteAsync(Lecturer.Id);
            TempData["SuccessMessage"] = "Lecturer deleted successfully!";
            return RedirectToPage("Index");
        }
    }
}

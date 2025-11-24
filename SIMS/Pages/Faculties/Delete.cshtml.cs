using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Faculties
{
    public class DeleteModel : PageModel
    {
        private readonly IFacultyService _facultyService;
        private readonly ILecturerService _lecturerService;

        public DeleteModel(IFacultyService facultyService, ILecturerService lecturerService)
        {
            _facultyService = facultyService;
            _lecturerService = lecturerService;
        }

        [BindProperty]
        public Faculty Faculty { get; set; } = new Faculty();
        public string ErrorMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var faculty = await _facultyService.GetByIdAsync(id);
            if (faculty == null)
            {
                return NotFound();
            }

            Faculty = faculty;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Check if faculty has lecturers
            var lecturers = await _lecturerService.GetByFacultyAsync(Faculty.Id);
            if (lecturers.Any())
            {
                ErrorMessage = $"Cannot delete this faculty. It has {lecturers.Count()} lecturer(s) associated with it.";
                return Page();
            }

            await _facultyService.DeleteAsync(Faculty.Id);
            TempData["SuccessMessage"] = "Faculty deleted successfully!";
            return RedirectToPage("Index");
        }
    }
}

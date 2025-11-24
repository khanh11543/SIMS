using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class EditModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IFacultyService _facultyService;

        public EditModel(ILecturerService lecturerService, IFacultyService facultyService)
        {
            _lecturerService = lecturerService;
            _facultyService = facultyService;
        }

        [BindProperty]
        public Lecturer Lecturer { get; set; } = new Lecturer();

        public IEnumerable<Faculty> Faculties { get; set; } = new List<Faculty>();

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
            Faculties = await _facultyService.GetAllAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            if (!ModelState.IsValid)
            {
                Faculties = await _facultyService.GetAllAsync();
                return Page();
            }

            // Check for duplicate email (excluding current lecturer)
            var allLecturers = await _lecturerService.GetAllAsync();
            if (allLecturers.Any(l => l.Id != Lecturer.Id && l.Email.Equals(Lecturer.Email, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Lecturer.Email", "Email already exists.");
                Faculties = await _facultyService.GetAllAsync();
                return Page();
            }
            
            // Check for duplicate phone (excluding current lecturer)
            if (!string.IsNullOrEmpty(Lecturer.Phone) && allLecturers.Any(l => l.Id != Lecturer.Id && l.Phone == Lecturer.Phone))
            {
                ModelState.AddModelError("Lecturer.Phone", "Phone number already exists.");
                Faculties = await _facultyService.GetAllAsync();
                return Page();
            }

            await _lecturerService.UpdateAsync(Lecturer);
            TempData["SuccessMessage"] = "Lecturer updated successfully!";
            return RedirectToPage("Index");
        }
    }
}

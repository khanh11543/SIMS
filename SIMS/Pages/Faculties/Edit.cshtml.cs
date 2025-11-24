using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Faculties
{
    public class EditModel : PageModel
    {
        private readonly IFacultyService _facultyService;

        public EditModel(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        [BindProperty]
        public Faculty Faculty { get; set; } = new Faculty();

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

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Check for duplicate email (excluding current faculty)
            var allFaculties = await _facultyService.GetAllAsync();
            if (!string.IsNullOrEmpty(Faculty.Email) && allFaculties.Any(f => f.Id != Faculty.Id && f.Email != null && f.Email.Equals(Faculty.Email, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Faculty.Email", "Email already exists.");
                return Page();
            }
            
            // Check for duplicate phone (excluding current faculty)
            if (!string.IsNullOrEmpty(Faculty.Phone) && allFaculties.Any(f => f.Id != Faculty.Id && f.Phone == Faculty.Phone))
            {
                ModelState.AddModelError("Faculty.Phone", "Phone number already exists.");
                return Page();
            }

            await _facultyService.UpdateAsync(Faculty);
            TempData["SuccessMessage"] = "Faculty updated successfully!";
            return RedirectToPage("Index");
        }
    }
}

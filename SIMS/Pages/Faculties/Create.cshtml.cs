using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Faculties
{
    public class CreateModel : PageModel
    {
        private readonly IFacultyService _facultyService;

        public CreateModel(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        [BindProperty]
        public Faculty Faculty { get; set; } = new Faculty { IsActive = true };

        public async Task<IActionResult> OnGetAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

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

            var allFaculties = await _facultyService.GetAllAsync();
            
            // Auto-generate Faculty Code
            var maxNumber = 0;
            foreach (var faculty in allFaculties)
            {
                if (faculty.FacultyCode.StartsWith("FAC") && faculty.FacultyCode.Length > 3)
                {
                    var numberPart = faculty.FacultyCode.Substring(3);
                    if (int.TryParse(numberPart, out int number) && number > maxNumber)
                    {
                        maxNumber = number;
                    }
                }
            }
            Faculty.FacultyCode = $"FAC{(maxNumber + 1):D3}"; // FAC001, FAC002, etc.
            
            // Check for duplicate email
            if (!string.IsNullOrEmpty(Faculty.Email) && allFaculties.Any(f => f.Email != null && f.Email.Equals(Faculty.Email, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Faculty.Email", "Email already exists.");
                return Page();
            }
            
            // Check for duplicate phone
            if (!string.IsNullOrEmpty(Faculty.Phone) && allFaculties.Any(f => f.Phone == Faculty.Phone))
            {
                ModelState.AddModelError("Faculty.Phone", "Phone number already exists.");
                return Page();
            }

            Faculty.CreatedAt = DateTime.Now;
            await _facultyService.CreateAsync(Faculty);
            TempData["SuccessMessage"] = $"Faculty created successfully with code: {Faculty.FacultyCode}";
            return RedirectToPage("Index");
        }
    }
}

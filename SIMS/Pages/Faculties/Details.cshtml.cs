using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Faculties
{
    public class DetailsModel : PageModel
    {
        private readonly IFacultyService _facultyService;

        public DetailsModel(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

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
    }
}

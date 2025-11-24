using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Faculties
{
    public class IndexModel : PageModel
    {
        private readonly IFacultyService _facultyService;

        public IndexModel(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        public IEnumerable<Faculty> Faculties { get; set; } = new List<Faculty>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null || currentUser.Role != Models.Enums.UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Faculties = await _facultyService.GetAllAsync();
            return Page();
        }
    }
}

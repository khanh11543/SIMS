using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace SIMS.Pages.Lecturers
{
    public class MyCoursesModel : PageModel
    {
        public IActionResult OnGet()
        {
            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null || currentUser.Role != Models.Enums.UserRole.Lecturer)
            {
                return RedirectToPage("/Account/Login");
            }

            return RedirectToPage("/Lecturers/MyProfile");
        }
    }
}

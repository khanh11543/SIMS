using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;

namespace SIMS.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            SessionHelper.ClearUser(HttpContext.Session);
            return RedirectToPage("/Account/Login");
        }
    }
}

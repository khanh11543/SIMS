using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly IUserService _userService;

        public IndexModel(IUserService userService)
        {
            _userService = userService;
        }

        public IEnumerable<User> Users { get; set; } = new List<User>();
        
        [BindProperty(SupportsGet = true)]
        public bool ShowInactive { get; set; } = false;

        [TempData]
        public string? Message { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser?.Role != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Users = await _userService.GetAllUsersAsync(includeInactive: ShowInactive);
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser?.Role != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            // Prevent admin from deleting themselves
            if (id == currentUser.Id)
            {
                Message = "You cannot delete your own account!";
                return RedirectToPage();
            }

            var success = await _userService.SoftDeleteAsync(id);
            Message = success ? "User deactivated successfully!" : "Failed to deactivate user.";
            
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRestoreAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser?.Role != UserRole.Admin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            var success = await _userService.RestoreAsync(id);
            Message = success ? "User restored successfully!" : "Failed to restore user.";
            
            return RedirectToPage();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SIMS.Pages.Account
{
    public class ChangePasswordModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public ChangePasswordModel(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Current password is required")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "New password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("NewPassword", ErrorMessage = "New password and confirmation password do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [TempData]
        public string? ErrorMessage { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public IActionResult OnGet()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var currentUser = SessionHelper.GetUser(HttpContext.Session);
            if (currentUser == null)
            {
                ErrorMessage = "User session not found. Please login again.";
                return RedirectToPage("/Account/Login");
            }

            // Verify current password
            var user = await _authService.AuthenticateAsync(currentUser.Username, CurrentPassword);
            if (user == null)
            {
                ErrorMessage = "Current password is incorrect.";
                return Page();
            }

            // Check if new password is same as current
            if (CurrentPassword == NewPassword)
            {
                ErrorMessage = "New password must be different from current password.";
                return Page();
            }

            // Update password
            var dbUser = await _userService.GetByIdAsync(currentUser.Id);
            if (dbUser == null)
            {
                ErrorMessage = "User not found.";
                return Page();
            }

            dbUser.PasswordHash = PasswordHasher.HashPassword(NewPassword);
            var result = await _userService.UpdateAsync(dbUser);

            if (result)
            {
                SuccessMessage = "Password changed successfully!";
                return Page();
            }
            else
            {
                ErrorMessage = "Failed to change password. Please try again.";
                return Page();
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Users
{
    public class EditModel : PageModel
    {
        private readonly IUserService _userService;

        public EditModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public User User { get; set; } = new User();

        [BindProperty]
        public string? NewPassword { get; set; }

        [BindProperty]
        public string? ConfirmPassword { get; set; }

        [TempData]
        public string? Message { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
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

            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            User = user;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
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

            // Validation
            if (string.IsNullOrWhiteSpace(User.Username))
            {
                ModelState.AddModelError("User.Username", "Username is required.");
            }

            if (await _userService.UsernameExistsAsync(User.Username, User.Id))
            {
                ModelState.AddModelError("User.Username", "Username already exists.");
            }

            if (await _userService.EmailExistsAsync(User.Email, User.Id))
            {
                ModelState.AddModelError("User.Email", "Email already exists.");
            }

            if (!string.IsNullOrWhiteSpace(NewPassword))
            {
                if (NewPassword != ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                }
                else
                {
                    // Update password
                    User.PasswordHash = PasswordHasher.HashPassword(NewPassword);
                }
            }
            else
            {
                // Keep existing password
                var existingUser = await _userService.GetByIdAsync(User.Id);
                if (existingUser != null)
                {
                    User.PasswordHash = existingUser.PasswordHash;
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var success = await _userService.UpdateAsync(User);
            
            if (success)
            {
                Message = "User updated successfully!";
                return RedirectToPage("Index");
            }

            ModelState.AddModelError(string.Empty, "Failed to update user.");
            return Page();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Users
{
    public class CreateModel : PageModel
    {
        private readonly IUserService _userService;

        public CreateModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public User User { get; set; } = new User();

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        [TempData]
        public string? Message { get; set; }

        public IActionResult OnGet()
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

            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("Password", "Password is required.");
            }

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
            }

            if (await _userService.UsernameExistsAsync(User.Username))
            {
                ModelState.AddModelError("User.Username", "Username already exists.");
            }

            if (await _userService.EmailExistsAsync(User.Email))
            {
                ModelState.AddModelError("User.Email", "Email already exists.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Hash password
            User.PasswordHash = PasswordHasher.HashPassword(Password);
            User.CreatedAt = DateTime.Now;
            User.IsActive = true;

            var success = await _userService.CreateAsync(User);
            
            if (success)
            {
                Message = "User created successfully!";
                return RedirectToPage("Index");
            }

            ModelState.AddModelError(string.Empty, "Failed to create user.");
            return Page();
        }
    }
}

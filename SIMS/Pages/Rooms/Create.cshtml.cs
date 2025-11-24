using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SIMS.Pages.Rooms
{
    public class CreateModel : PageModel
    {
        private readonly IRoomService _roomService;

        public CreateModel(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [BindProperty]
        public Room Room { get; set; } = new Room { IsActive = true };

        public IActionResult OnGet()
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

            // Check if room code already exists
            var existingRoom = await _roomService.GetByCodeAsync(Room.RoomCode);
            if (existingRoom != null)
            {
                ModelState.AddModelError("Room.RoomCode", "Room code already exists.");
                return Page();
            }

            await _roomService.CreateAsync(Room);
            TempData["SuccessMessage"] = "Room created successfully!";
            return RedirectToPage("Index");
        }
    }
}

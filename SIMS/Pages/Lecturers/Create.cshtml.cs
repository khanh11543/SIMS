using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;

namespace SIMS.Pages.Lecturers
{
    public class CreateModel : PageModel
    {
        private readonly ILecturerService _lecturerService;
        private readonly IFacultyService _facultyService;

        public CreateModel(ILecturerService lecturerService, IFacultyService facultyService)
        {
            _lecturerService = lecturerService;
            _facultyService = facultyService;
        }

        [BindProperty]
        public Lecturer Lecturer { get; set; } = new Lecturer { IsActive = true, JoinDate = DateTime.Now };

        public IEnumerable<Faculty> Faculties { get; set; } = new List<Faculty>();

        public async Task<IActionResult> OnGetAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            Faculties = await _facultyService.GetAllAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userRole = SessionHelper.GetUserRole(HttpContext);
            if (userRole != UserRole.Admin && userRole != UserRole.FacultyAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            if (!ModelState.IsValid)
            {
                Faculties = await _facultyService.GetAllAsync();
                return Page();
            }

            var allLecturers = await _lecturerService.GetAllAsync();
            
            // Auto-generate Lecturer Code
            var maxNumber = 0;
            foreach (var lecturer in allLecturers)
            {
                if (lecturer.LecturerCode.StartsWith("LEC") && lecturer.LecturerCode.Length > 3)
                {
                    var numberPart = lecturer.LecturerCode.Substring(3);
                    if (int.TryParse(numberPart, out int number) && number > maxNumber)
                    {
                        maxNumber = number;
                    }
                }
            }
            Lecturer.LecturerCode = $"LEC{(maxNumber + 1):D3}"; // LEC001, LEC002, etc.
            
            // Check for duplicate email
            if (allLecturers.Any(l => l.Email.Equals(Lecturer.Email, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Lecturer.Email", "Email already exists.");
                Faculties = await _facultyService.GetAllAsync();
                return Page();
            }
            
            // Check for duplicate phone
            if (!string.IsNullOrEmpty(Lecturer.Phone) && allLecturers.Any(l => l.Phone == Lecturer.Phone))
            {
                ModelState.AddModelError("Lecturer.Phone", "Phone number already exists.");
                Faculties = await _facultyService.GetAllAsync();
                return Page();
            }

            await _lecturerService.CreateAsync(Lecturer);
            TempData["SuccessMessage"] = $"Lecturer created successfully with code: {Lecturer.LecturerCode}";
            return RedirectToPage("Index");
        }
    }
}

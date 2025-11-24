using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly IStudentService _studentService;

        public CreateModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public Student Student { get; set; } = new Student();

        public string? ErrorMessage { get; set; }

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

            try
            {
                // Auto-generate Student Code
                var allStudents = await _studentService.GetAllStudentsAsync();
                
                // Check for duplicate email
                if (allStudents.Any(s => s.Email.Equals(Student.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    ModelState.AddModelError("Student.Email", "Email already exists.");
                    return Page();
                }
                
                // Check for duplicate phone
                if (!string.IsNullOrEmpty(Student.Phone) && allStudents.Any(s => s.Phone == Student.Phone))
                {
                    ModelState.AddModelError("Student.Phone", "Phone number already exists.");
                    return Page();
                }
                
                var maxNumber = 0;
                
                foreach (var student in allStudents)
                {
                    if (student.StudentCode.StartsWith("SV") && student.StudentCode.Length > 2)
                    {
                        var numberPart = student.StudentCode.Substring(2);
                        if (int.TryParse(numberPart, out int number) && number > maxNumber)
                        {
                            maxNumber = number;
                        }
                    }
                }
                
                Student.StudentCode = $"SV{(maxNumber + 1):D3}"; // SV001, SV002, etc.
                Student.EnrollmentDate = DateTime.Now;
                Student.IsActive = true;
                Student.GPA = 0; // Default GPA
                
                await _studentService.CreateStudentAsync(Student);
                TempData["SuccessMessage"] = $"Student created successfully with code: {Student.StudentCode}";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly IStudentService _studentService;

        public EditModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public Student Student { get; set; } = new Student();

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!SessionHelper.IsAuthenticated(HttpContext.Session))
            {
                return RedirectToPage("/Account/Login");
            }

            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            Student = student;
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
                // Check for duplicate email (excluding current student)
                var allStudents = await _studentService.GetAllStudentsAsync();
                if (allStudents.Any(s => s.Id != Student.Id && s.Email.Equals(Student.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    ModelState.AddModelError("Student.Email", "Email already exists.");
                    return Page();
                }
                
                // Check for duplicate phone (excluding current student)
                if (!string.IsNullOrEmpty(Student.Phone) && allStudents.Any(s => s.Id != Student.Id && s.Phone == Student.Phone))
                {
                    ModelState.AddModelError("Student.Phone", "Phone number already exists.");
                    return Page();
                }
                
                await _studentService.UpdateStudentAsync(Student);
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

using System.ComponentModel.DataAnnotations;

namespace SIMS.Models
{
    public class Class
    {
        public int Id { get; set; }

        [Required]
        public string ClassCode { get; set; } = string.Empty;

        [Required]
        public string ClassName { get; set; } = string.Empty;

        [Required]
        public int CourseId { get; set; }

        public int? LecturerId { get; set; }

        [Required]
        public int MaxStudents { get; set; } = 40;

        public int CurrentStudents { get; set; } = 0;

        public string? Semester { get; set; }

        public int? Year { get; set; }

        public bool IsActive { get; set; } = true;

        public string? Notes { get; set; }
    }
}

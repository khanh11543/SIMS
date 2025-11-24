using SIMS.Models.Enums;

namespace SIMS.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int ClassId { get; set; } // Link to specific class
        public DateTime EnrollmentDate { get; set; }
        public EnrollmentStatus Status { get; set; }
        public double? Grade { get; set; }
        public string Semester { get; set; } = string.Empty;
        public int Year { get; set; }
    }
}

namespace SIMS.Models
{
    public class Lecturer
    {
        public int Id { get; set; }
        public string LecturerCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int FacultyId { get; set; }
        public string? Degree { get; set; } // Bachelor, Master, PhD
        public string? Specialization { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public int? UserId { get; set; }
    }
}

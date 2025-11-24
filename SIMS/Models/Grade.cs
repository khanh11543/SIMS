namespace SIMS.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        
        // Attendance Score (5-10%)
        public double? AttendanceScore { get; set; }
        public double AttendanceWeight { get; set; } = 10; // Default 10%
        
        // Regular Assessment Score (20-30%)
        public double? RegularScore { get; set; }
        public double RegularWeight { get; set; } = 20; // Default 20%
        
        // Midterm Score (20-30%)
        public double? MidtermScore { get; set; }
        public double MidtermWeight { get; set; } = 30; // Default 30%
        
        // Final Exam Score (40-50%)
        public double? FinalScore { get; set; }
        public double FinalWeight { get; set; } = 40; // Default 40%
        
        // Calculated fields
        public double? TotalScore => CalculateTotalScore();
        public string? LetterGrade => CalculateLetterGrade();
        public bool IsPassed => TotalScore >= 5.0;
        
        public string? Notes { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        
        private double? CalculateTotalScore()
        {
            // Only calculate if at least final score is entered
            if (!FinalScore.HasValue)
                return null;
                
            double total = 0;
            double totalWeight = 0;
            
            if (AttendanceScore.HasValue)
            {
                total += AttendanceScore.Value * AttendanceWeight / 100;
                totalWeight += AttendanceWeight;
            }
            
            if (RegularScore.HasValue)
            {
                total += RegularScore.Value * RegularWeight / 100;
                totalWeight += RegularWeight;
            }
            
            if (MidtermScore.HasValue)
            {
                total += MidtermScore.Value * MidtermWeight / 100;
                totalWeight += MidtermWeight;
            }
            
            if (FinalScore.HasValue)
            {
                total += FinalScore.Value * FinalWeight / 100;
                totalWeight += FinalWeight;
            }
            
            // Normalize to ensure total is out of 10
            if (totalWeight > 0)
                return Math.Round(total * 100 / totalWeight, 2);
                
            return null;
        }
        
        private string? CalculateLetterGrade()
        {
            if (!TotalScore.HasValue)
                return null;
                
            var score = TotalScore.Value;
            
            if (score >= 9.0) return "A+";
            if (score >= 8.5) return "A";
            if (score >= 8.0) return "B+";
            if (score >= 7.0) return "B";
            if (score >= 6.5) return "C+";
            if (score >= 5.5) return "C";
            if (score >= 5.0) return "D+";
            if (score >= 4.0) return "D";
            return "F";
        }
    }
}

using SIMS.Models.Enums;

namespace SIMS.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int RoomId { get; set; }
        public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday, etc.
        public TimeSlot TimeSlot { get; set; } // Slot 1-4
        public TimeSpan StartTime { get; set; } // Computed from TimeSlot
        public TimeSpan EndTime { get; set; } // Computed from TimeSlot
        public DateTime StartDate { get; set; } // Start date of the schedule period
        public DateTime EndDate { get; set; } // End date of the schedule period
        public string? Notes { get; set; }
        public bool IsActive { get; set; } = true;

        // Helper method to set times based on slot
        public void SetTimesFromSlot()
        {
            var (start, end) = TimeSlot.GetTimeRange();
            StartTime = start;
            EndTime = end;
        }
    }
}

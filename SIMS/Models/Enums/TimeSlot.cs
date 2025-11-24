namespace SIMS.Models.Enums
{
    public enum TimeSlot
    {
        Slot1 = 1,  // 7:00 - 9:30
        Slot2 = 2,  // 10:00 - 11:30
        Slot3 = 3,  // 12:30 - 15:00
        Slot4 = 4   // 15:15 - 17:45
    }

    public static class TimeSlotExtensions
    {
        public static (TimeSpan Start, TimeSpan End) GetTimeRange(this TimeSlot slot)
        {
            return slot switch
            {
                TimeSlot.Slot1 => (new TimeSpan(7, 0, 0), new TimeSpan(9, 30, 0)),
                TimeSlot.Slot2 => (new TimeSpan(10, 0, 0), new TimeSpan(11, 30, 0)),
                TimeSlot.Slot3 => (new TimeSpan(12, 30, 0), new TimeSpan(15, 0, 0)),
                TimeSlot.Slot4 => (new TimeSpan(15, 15, 0), new TimeSpan(17, 45, 0)),
                _ => (TimeSpan.Zero, TimeSpan.Zero)
            };
        }

        public static string GetDisplayName(this TimeSlot slot)
        {
            return slot switch
            {
                TimeSlot.Slot1 => "Slot 1 (7:00 - 9:30)",
                TimeSlot.Slot2 => "Slot 2 (10:00 - 11:30)",
                TimeSlot.Slot3 => "Slot 3 (12:30 - 15:00)",
                TimeSlot.Slot4 => "Slot 4 (15:15 - 17:45)",
                _ => "Unknown Slot"
            };
        }

        public static string GetShortName(this TimeSlot slot)
        {
            return slot switch
            {
                TimeSlot.Slot1 => "Slot 1",
                TimeSlot.Slot2 => "Slot 2",
                TimeSlot.Slot3 => "Slot 3",
                TimeSlot.Slot4 => "Slot 4",
                _ => "Unknown"
            };
        }
    }
}

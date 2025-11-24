namespace SIMS.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomCode { get; set; } = string.Empty;
        public string RoomName { get; set; } = string.Empty;
        public string Building { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string? RoomType { get; set; } // Classroom, Lab, Hall
        public string? Equipment { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

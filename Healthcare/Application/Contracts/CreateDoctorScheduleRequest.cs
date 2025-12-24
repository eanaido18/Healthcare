namespace Healthcare.Application.Contracts
{
    public class CreateDoctorScheduleRequest
    {
        public int DayOfWeek { get; set; }     // 1–7
        public string StartTime { get; set; } = null!; // "09:00"
        public string EndTime { get; set; } = null!;   // "12:00"
        public int SlotMinutes { get; set; }   // 15 / 30 / 60
        public string TimeZone { get; set; } = "Asia/Jakarta";
    }
}

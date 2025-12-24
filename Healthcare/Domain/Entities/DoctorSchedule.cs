namespace Healthcare.Domain.Entities
{
    public class DoctorSchedule
    {
        public int Id { get; set; }

        public int DoctorId { get; set; } = 0;
        public Doctor Doctor { get; set; } = null!;

        // Senin = 1, Minggu = 7
        public int DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // ⬇⬇ TAMBAHAN WAJIB
        public int SlotMinutes { get; set; }   // 15 / 30 / 60
        public string TimeZone { get; set; } = "Asia/Jakarta";
    }
}

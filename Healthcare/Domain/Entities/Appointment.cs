namespace Healthcare.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public string PatientName { get; set; } = null!;

        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }

        public bool IsCancelled { get; set; } = false;
    }


    public enum AppointmentStatus
    {
        Booked = 1,
        Cancelled = 2
    }

}

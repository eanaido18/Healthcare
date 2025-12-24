namespace Healthcare.Application.Contracts
{
    public class CreateAppointmentRequest
    {
        public int DoctorId { get; set; }

        public string PatientName { get; set; } = null!;

        // waktu mulai appointment (local time)
        public DateTime Start { get; set; }

        // 15 / 30 / 60
        public int DurationMinutes { get; set; }
    }

}

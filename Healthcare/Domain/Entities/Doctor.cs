using Healthcare.Domain.Entities;

public class Doctor
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public string Specialty { get; set; } = null!;

    public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

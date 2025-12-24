using Healthcare.Application.Contracts;

namespace Healthcare.Application.Interfaces
{
    public interface IDoctorScheduleService
    {
        Task<int> CreateAsync(int doctorId, CreateDoctorScheduleRequest req);
    }

}

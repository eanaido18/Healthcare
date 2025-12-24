using Healthcare.Application.Contracts;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Exceptions;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Application.Services
{
    public class DoctorScheduleService
    {
        private readonly AppDbContext _db;

        public DoctorScheduleService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(
    int doctorId,
    CreateDoctorScheduleRequest req)
        {
            if (!TimeSpan.TryParse(req.StartTime, out var start))
                throw new BadRequestException("Invalid startTime format (HH:mm)");

            if (!TimeSpan.TryParse(req.EndTime, out var end))
                throw new BadRequestException("Invalid endTime format (HH:mm)");

            if (start >= end)
                throw new BadRequestException("startTime must be before endTime");

            if (req.SlotMinutes is not (15 or 30 or 60))
                throw new BadRequestException("SlotMinutes must be 15, 30, or 60");

            var schedule = new DoctorSchedule
            {
                DoctorId = doctorId,
                DayOfWeek = req.DayOfWeek,
                StartTime = start,
                EndTime = end,
                SlotMinutes = req.SlotMinutes,
                TimeZone = req.TimeZone
            };

            _db.DoctorSchedules.Add(schedule);
            await _db.SaveChangesAsync();

            return schedule.Id;
        }
    }

}

using Healthcare.Application.Contracts;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;

public class AvailabilityService
{
    private readonly AppDbContext _db;

    public AvailabilityService(AppDbContext context)
    {
        _db = context;
    }

    public async Task<List<AvailabilitySlotDto>> GetAvailabilityAsync(
    int doctorId,
    DateTime from,
    DateTime to,
    int slotMinutes)
    {
        var schedules = await _db.DoctorSchedules
            .Where(s => s.DoctorId == doctorId)
            .ToListAsync();

        var appointments = await _db.Appointments
            .Where(a =>
                a.DoctorId == doctorId &&
                !a.IsCancelled &&
                a.StartTime < to &&
                a.StartTime.AddMinutes(a.DurationMinutes) > from)
            .ToListAsync();

        var result = new List<AvailabilitySlotDto>();

        var start = GetNextScheduleDate(from, schedules);

            foreach (var day in EachDay(start, to.Date))
        {
            var dayOfWeek = day.DayOfWeek == DayOfWeek.Sunday
                ? 7
                : (int)day.DayOfWeek;

            var daySchedules = schedules
                .Where(s =>
                    s.DayOfWeek == dayOfWeek &&
                    s.SlotMinutes == slotMinutes);

            var dayAppointments = appointments
                .Where(a => a.StartTime.Date == day.Date)
                .ToList();

            foreach (var sched in daySchedules)
            {
                var slotStart = day.Add(sched.StartTime);
                var workEnd = day.Add(sched.EndTime);

                while (slotStart.AddMinutes(slotMinutes) <= workEnd)
                {
                    var slotEnd = slotStart.AddMinutes(slotMinutes);

                    var overlap = dayAppointments.Any(a =>
                        slotStart < a.StartTime.AddMinutes(a.DurationMinutes) &&
                        a.StartTime < slotEnd);

                    if (!overlap)
                    {
                        result.Add(new AvailabilitySlotDto(slotStart, slotEnd));
                    }

                    slotStart = slotStart.AddMinutes(slotMinutes);
                }
            }
        }

        return result;
    }

    private DateTime GetNextScheduleDate(
    DateTime from,
    List<DoctorSchedule> schedules)
    {
        var validDays = schedules
            .Select(s => s.DayOfWeek == 7 ? 0 : s.DayOfWeek)
            .Distinct()
            .ToList();

        var date = from.Date;

        while (!validDays.Contains((int)date.DayOfWeek))
        {
            date = date.AddDays(1);
        }

        return date;
    }

    private IEnumerable<DateTime> EachDay(DateTime from, DateTime to)
    {
        for (var day = from; day <= to; day = day.AddDays(1))
            yield return day;
    }


}

using Healthcare.Application.Contracts;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Exceptions;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class AppointmentService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public AppointmentService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<int> CreateAsync(CreateAppointmentRequest req)
    {
        var start = RoundTo5Minutes(req.Start);

        var appointment = new Appointment
        {
            DoctorId = req.DoctorId,
            PatientName = req.PatientName,
            StartTime = start,
            DurationMinutes = req.DurationMinutes
        };

        _db.Appointments.Add(appointment);

        try
        {
            await _db.SaveChangesAsync();
            return appointment.Id;
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("Slot already booked");
        }
    }

    public async Task CancelAsync(int id)
    {
        var appt = await _db.Appointments.FindAsync(id)
            ?? throw new BadRequestException("Appointment not found");


        if (appt.StartTime <= _clock.Now.AddHours(2))
            throw new ConflictException("Cancellation cutoff passed");


        appt.IsCancelled = true;
        await _db.SaveChangesAsync();
    }

    public static DateTime RoundTo5Minutes(DateTime dt)
    {
        var minutes = (dt.Minute + 2) / 5 * 5;
        return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, 0, 0)
            .AddMinutes(minutes);
    }


    public DateTime ConvertToUtc(DateTime local, string timeZone)
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        return TimeZoneInfo.ConvertTimeToUtc(local, tz);
    }

}


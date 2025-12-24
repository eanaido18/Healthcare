using Healthcare.Application.Contracts;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Exceptions;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Healthcare.Tests
{
    public class AppointmentConcurrencyTests
    {
        private readonly AppointmentService _service;
        private readonly AppDbContext _db;
        private readonly AvailabilityService _availabilityService;

        private readonly FakeClock _clock;

        public AppointmentConcurrencyTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer("Server=.;Database=HealthcareDb;Trusted_Connection=True;TrustServerCertificate=True")
                .Options;

            _db = new AppDbContext(options);

            _clock = new FakeClock
            {
                Now = DateTime.UtcNow
            };

            _service = new AppointmentService(_db, _clock);
            _availabilityService = new AvailabilityService(_db);
        }


        [Fact]
        public async Task Only_One_Appointment_Can_Be_Created_For_Same_Slot()
        {
            var request = new CreateAppointmentRequest
            {
                DoctorId = 1,
                PatientName = "Test",
                Start = DateTime.Today.AddHours(10),
                DurationMinutes = 30
            };

            var tasks = Enumerable.Range(1, 10)
                .Select(_ => Task.Run(() => TryCreate(request)))
                .ToList();

            await Task.WhenAll(tasks);

            var count = await _db.Appointments.CountAsync();

            Assert.Equal(1, count);
        }

        private async Task TryCreate(CreateAppointmentRequest req)
        {
            try
            {
                await _service.CreateAsync(req);
            }
            catch (ConflictException)
            {
                // expected
            }
        }

        [Fact]
        public async Task Generate_Availability_Basic()
        {
            // Arrange
            var monday = Next(DayOfWeek.Monday);

            _db.DoctorSchedules.Add(new DoctorSchedule
            {
                DoctorId = 1,
                DayOfWeek = 1, // Senin
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(12, 0, 0)
            });

            await _db.SaveChangesAsync();

            // Act
            var result = await _availabilityService.GetAvailabilityAsync(
                doctorId: 1,
                from: monday,
                to: monday,
                slotMinutes: 30
            );

            // Assert
            Assert.Equal(6, result.Count);
            Assert.Equal(monday.AddHours(9), result[0].Start);
            Assert.Equal(monday.AddHours(11).AddMinutes(30), result[^1].Start);
        }

        private DateTime Next(DayOfWeek day)
        {
            var date = DateTime.Today;
            while (date.DayOfWeek != day)
                date = date.AddDays(1);
            return date;
        }

        [Fact]
        public async Task Booking_Removes_Availability()
        {
            var date = Next(DayOfWeek.Monday);

            await _service.CreateAsync(new CreateAppointmentRequest
            {
                DoctorId = 1,
                PatientName = "A",
                Start = date.AddHours(9).AddMinutes(30),
                DurationMinutes = 30
            });

            var slots = await _availabilityService.GetAvailabilityAsync(
                1, date, date, 30);

            Assert.DoesNotContain(slots, s =>
                s.Start == date.AddHours(9).AddMinutes(30));
        }

        [Fact]
        public async Task Booking_Overlap_Should_Fail()
        {
            var date = Next(DayOfWeek.Monday);

            await _service.CreateAsync(new CreateAppointmentRequest
            {
                DoctorId = 1,
                PatientName = "A",
                Start = date.AddHours(9).AddMinutes(30),
                DurationMinutes = 30
            });

            await Assert.ThrowsAsync<ConflictException>(() =>
                _service.CreateAsync(new CreateAppointmentRequest
                {
                    DoctorId = 1,
                    PatientName = "B",
                    Start = date.AddHours(9).AddMinutes(45),
                    DurationMinutes = 30
                }));
        }

        [Fact]
        public async Task Booking_At_End_Should_Fail()
        {
            var date = Next(DayOfWeek.Monday);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _service.CreateAsync(new CreateAppointmentRequest
                {
                    DoctorId = 1,
                    PatientName = "A",
                    Start = date.AddHours(12),
                    DurationMinutes = 30
                }));
        }

        [Fact]
        public async Task Cancel_Before_Cutoff_Should_Succeed()
        {
            var date = Next(DayOfWeek.Monday);

            var apptId = await _service.CreateAsync(new CreateAppointmentRequest
            {
                DoctorId = 1,
                PatientName = "A",
                Start = date.AddHours(10),
                DurationMinutes = 30
            });

            // now = 07:30 (2.5 jam sebelum)
            _clock.Now = date.AddHours(7).AddMinutes(30).ToUniversalTime();

            await _service.CancelAsync(apptId);

            var appt = await _db.Appointments.FindAsync(apptId);
            Assert.True(appt!.IsCancelled);
        }

    }
}
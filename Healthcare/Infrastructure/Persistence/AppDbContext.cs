using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection.Emit;

namespace Healthcare.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Doctor
            modelBuilder.Entity<Doctor>(e =>
            {
                e.Property(x => x.Name).IsRequired();
                e.Property(x => x.Specialty).IsRequired();
            });

            // DoctorSchedule
            modelBuilder.Entity<DoctorSchedule>(e =>
            {
                e.Property(x => x.TimeZone).IsRequired();
                e.Property(x => x.SlotMinutes).IsRequired();

                e.HasOne(x => x.Doctor)
                 .WithMany(d => d.Schedules)
                 .HasForeignKey(x => x.DoctorId);
            });

            // Appointment UNIQUE (anti double booking)
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.StartTime })
                .IsUnique();

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor
                {
                    Id = 1,
                    Name = "Dr. Andi",
                    Specialty = "General Practitioner"
                }
            );

            modelBuilder.Entity<DoctorSchedule>().HasData(
                new DoctorSchedule
                {
                    Id = 1,
                    DoctorId = 1,
                    DayOfWeek = 1, // Monday
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    SlotMinutes = 30,
                    TimeZone = "Asia/Jakarta"
                }
            );

        }

    }

}

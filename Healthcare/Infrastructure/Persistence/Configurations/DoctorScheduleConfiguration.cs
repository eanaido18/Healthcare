using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Persistence.Configurations
{
    public class DoctorScheduleConfiguration
        : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SlotMinutes)
                   .IsRequired();

            builder.Property(x => x.TimeZone)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(x => x.DayOfWeek)
                   .IsRequired();

            builder.HasOne(x => x.Doctor)
                   .WithMany(d => d.Schedules)
                   .HasForeignKey(x => x.DoctorId);
        }
    }
}

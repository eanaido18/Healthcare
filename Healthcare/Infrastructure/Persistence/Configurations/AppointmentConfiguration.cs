using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Persistence.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.DoctorId, x.StartTime })
                   .IsUnique();

            builder.Property(x => x.PatientName)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }

}

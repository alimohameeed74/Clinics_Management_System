using Clinics_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinics_Management_System.Configurations
{
    public class AppointmentConfigurations : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(b => b.AppointmentStatus).HasConversion<string>();

            builder.HasOne(b => b.Doctor)
                .WithMany(b => b.Appointments)
                .HasForeignKey(b => b.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Patient)
                .WithMany(b => b.Appointments)
                .HasForeignKey(b => b.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(b =>
            {
                b.HasCheckConstraint(
                    "CK_AppointmentStatus_Values"
                    , "AppointmentStatus in ('Scheduled','Completed','Cancelled','NoShow')"
                    );
            });

            builder.ToTable(b =>
            {
                b.HasCheckConstraint(
                    "CK_StartTime_EndTime",
                    "EndTime > StartTime"
                    );
            });

            builder.HasIndex(a => new { a.DoctorId, a.StartTime });
        }
    }
}

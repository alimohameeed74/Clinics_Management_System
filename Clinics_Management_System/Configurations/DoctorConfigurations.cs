using Clinics_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinics_Management_System.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(b => b.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(b => b.FullName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(b => b.Phone).IsUnique();
            builder.Property(b => b.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(b => b.Email).IsUnique();
            builder.Property(b => b.Title).HasMaxLength(20)
            .HasConversion<string>();
            builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Doctor_Title",
                "[Title] IN ('Resident', 'Specialist', 'Consultant')"
            ));
            builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Experience_Values",
                "YearOfExperience >= 0"
            ));
            builder.Property(b => b.YearOfExperience).HasDefaultValue(0);
            builder.HasOne(b => b.Clinic)
                .WithMany(c => c.Doctors)
                .HasForeignKey(b => b.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

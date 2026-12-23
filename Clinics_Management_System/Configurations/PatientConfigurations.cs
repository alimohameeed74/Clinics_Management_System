using Clinics_Management_System.Entities;
using Clinics_Management_System.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinics_Management_System.Configurations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(b => b.FullName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Email).HasMaxLength(100);
            builder.Property(b => b.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(b => b.Phone).IsUnique();
            builder.Property(b => b.DateOfBirth).IsRequired();
            builder.Property(b => b.Gender).HasConversion<string>().IsRequired();

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Gender_Values",
                "Gender in ('Male','Female')"
            ));

        }
    }
}

using Clinics_Management_System.DTOs.Doctor;
using FluentValidation;

namespace Clinics_Management_System.Validators.Doctors
{
    public class CreateDoctorDtoValidator:AbstractValidator<CreateDoctorDto>
    {
        public CreateDoctorDtoValidator()
        {
            RuleFor(d => d.FullName)
               .NotEmpty()
               .WithMessage("Full name is required.")
               .Length(3, 100)
               .WithMessage("Full name must be between 3 and 100 characters.");

            RuleFor(d => d.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Enter a valid email address.")
                .MaximumLength(100)
                .WithMessage("Email must not exceed 100 characters.");

            RuleFor(d => d.Title)
                .IsInEnum()
                .WithMessage("Invalid doctor title.");

            RuleFor(c => c.Phone)
                .NotEmpty()
                .WithMessage("Phone is required.")
                .Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Enter a valid Egyptian mobile number.");

            RuleFor(d => d.YearOfExperience)
                .InclusiveBetween(0, 80)
                .WithMessage("Year of experience must be between 0 and 80.");

            RuleFor(d => d.ClinicId)
                .GreaterThan(0)
                .WithMessage("Clinic ID must be greater than 0.");
        }
    }
}

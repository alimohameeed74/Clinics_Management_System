using Clinics_Management_System.DTOs.Patient;
using FluentValidation;

namespace Clinics_Management_System.Validators.Patients
{
    public class CreatePatientDtoValidator:AbstractValidator<CreatePatientDto>
    {

        public CreatePatientDtoValidator()
        {
            RuleFor(d => d.FullName)
               .NotEmpty()
               .WithMessage("Full name is required.")
               .Length(3, 100)
               .WithMessage("Full name must be between 3 and 100 characters.");

            RuleFor(p => p.Email)
                .EmailAddress()
                .WithMessage("Enter a valid email address.")
                .MaximumLength(100)
                .WithMessage("Email must not exceed 100 characters.")
                .When(p => !string.IsNullOrWhiteSpace(p.Email));

            RuleFor(p => p.Phone)
                .NotEmpty()
                .WithMessage("Phone is required.")
                .Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Enter a valid Egyptian mobile number.");

            RuleFor(p => p.Gender)
                .IsInEnum()
                .WithMessage("Invalid gender.");

            RuleFor(p => p.DateOfBirth)
                .NotEmpty()
                .WithMessage("Date of birth is required.")
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("Date of birth must be in the past.");
        }
    }
}

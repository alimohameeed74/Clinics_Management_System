using Clinics_Management_System.DTOs.Clinic;
using FluentValidation;

namespace Clinics_Management_System.Validators.Clinics
{
    public class UpdateClinicDtoValidator:AbstractValidator<UpdateClinicDto>
    {
        public UpdateClinicDtoValidator()
        {
            RuleFor(c => c.Name)
               .NotEmpty()
               .WithMessage("Name is required.")
               .Length(3, 100)
               .WithMessage("Name must between 3 and 100 characters.");

            RuleFor(c => c.Speciality)
                .NotEmpty()
                .WithMessage("Speciality is required.")
                .Length(2, 100)
                .WithMessage("Speciality must between 2 and 100 100 characters.");

            RuleFor(c => c.Location)
                .NotEmpty()
                .WithMessage("Location is required.")
                  .Length(2, 100)
                .WithMessage("Location must between 2 and 100 100 characters.");

            RuleFor(c => c.Phone)
                .NotEmpty()
                .WithMessage("Phone is required.")
                .Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Enter a valid Egyptian mobile number");
        }
    }
}

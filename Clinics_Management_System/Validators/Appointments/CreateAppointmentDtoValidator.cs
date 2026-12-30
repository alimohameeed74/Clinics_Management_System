using Clinics_Management_System.DTOs.Appointment;
using FluentValidation;

namespace Clinics_Management_System.Validators.Appointments
{
    public class CreateAppointmentDtoValidator:AbstractValidator<CreateAppointmentDto>
    {
        private static int[] AllowedDurations = [15,30,45,60];
        public CreateAppointmentDtoValidator()
        {
            RuleFor(a => a.DoctorId)
                .GreaterThan(0)
                .WithMessage("Doctor ID must be greater than 0.");
            RuleFor(a => a.PatientId)
                .GreaterThan(0)
                .WithMessage("Patient ID must be greater than 0.");
            RuleFor(a => a.StartTime)
                .GreaterThan(_ =>DateTime.UtcNow)
                .WithMessage($"The appointment must start in the future");

            RuleFor(a => a.Duration)
                .Must(duration => AllowedDurations.Contains(duration))
                 .WithMessage($"The duration must be 15 , 30 , 45 , 60 mins");
        }
    }
}

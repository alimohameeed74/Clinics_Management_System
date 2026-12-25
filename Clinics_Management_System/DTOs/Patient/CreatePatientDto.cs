using Clinics_Management_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Clinics_Management_System.DTOs.Patient
{
    public class CreatePatientDto
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }

        public string Phone { get; set; } = null!;

        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}

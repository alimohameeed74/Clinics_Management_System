using Clinics_Management_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Clinics_Management_System.DTOs.Patient
{
    public class UpdatePatientDto
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }

        [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone must be exactly 11 digits")]
        public string Phone { get; set; } = null!;

        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}

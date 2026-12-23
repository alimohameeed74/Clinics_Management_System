using Clinics_Management_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Clinics_Management_System.DTOs.Doctor
{
    public class CreateDoctorDto
    {

        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        [EnumDataType(typeof(DoctorTitle))]
        public DoctorTitle Title { get; set; }

        [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone must be exactly 11 digits")]
        public string Phone { get; set; } = null!;
        [Range(0,80)]
        public int YearOfExperience { get; set; }
        public int ClinicId { get; set; }
    }
}

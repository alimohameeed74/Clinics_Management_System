using System.ComponentModel.DataAnnotations;

namespace Clinics_Management_System.DTOs.Clinic
{
    public class UpdateClinicDto
    {
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Location { get; set; } = null!;

        [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone must be exactly 11 digits")]
        public string Phone { get; set; } = null!;
    }
}

using System.ComponentModel.DataAnnotations;

namespace Clinics_Management_System.DTOs.Clinic
{
    public class UpdateClinicDto
    {
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Location { get; set; } = null!;


        public string Phone { get; set; } = null!;
    }
}

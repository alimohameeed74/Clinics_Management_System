using Clinics_Management_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Clinics_Management_System.DTOs.Doctor
{
    public class CreateDoctorDto
    {

        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DoctorTitle Title { get; set; }

        public string Phone { get; set; } = null!;
        public int YearOfExperience { get; set; }
        public int ClinicId { get; set; }
    }
}

using Clinics_Management_System.Entities.Enums;

namespace Clinics_Management_System.DTOs.Doctor
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DoctorTitle Title { get; set; }
        public string Phone { get; set; } = null!;
        public int YearOfExperience { get; set; }
        public DoctorClinicDto Clinic { get; set; } = null!;
    }
}

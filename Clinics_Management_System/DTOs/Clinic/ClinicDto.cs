namespace Clinics_Management_System.DTOs.Clinic
{
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}

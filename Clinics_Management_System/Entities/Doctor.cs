using Clinics_Management_System.Entities.Enums;

namespace Clinics_Management_System.Entities
{
    public class Doctor:BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DoctorTitle Title { get; set; } 
        public string Phone { get; set; } = null!;
        public int YearOfExperience { get; set; }
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}

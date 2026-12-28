using Clinics_Management_System.Entities.Enums;

namespace Clinics_Management_System.Entities
{
    public class Patient:BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; } 
        public string Phone { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}

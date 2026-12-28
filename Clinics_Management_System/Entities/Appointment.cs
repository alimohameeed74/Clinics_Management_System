using Clinics_Management_System.Entities.Enums;

namespace Clinics_Management_System.Entities
{
    public class Appointment:BaseEntity
    {
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Scheduled;
    }
}

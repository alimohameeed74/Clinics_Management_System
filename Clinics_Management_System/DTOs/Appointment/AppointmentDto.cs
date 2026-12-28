using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.Entities.Enums;

namespace Clinics_Management_System.DTOs.Appointment
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public AppointmentPatientDto Patient { get; set; } = null!;
        public DoctorDto Doctor { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; } 

    }
}

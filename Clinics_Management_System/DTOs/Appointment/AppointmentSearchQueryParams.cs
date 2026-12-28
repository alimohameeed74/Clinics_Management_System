namespace Clinics_Management_System.DTOs.Appointment
{
    public class AppointmentSearchQueryParams
    {
        public int? DoctorId { get; set; }
        public DateOnly? Date { get; set; }
    }
}

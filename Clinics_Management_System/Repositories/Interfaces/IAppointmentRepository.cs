using Clinics_Management_System.Entities;

namespace Clinics_Management_System.Repositories.Interfaces
{
    public interface IAppointmentRepository:IGenericRepository<Appointment>
    {
        Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> IsDoctorHasOverlap(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<bool> IsPatientHasOverlap(int patientId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);

        Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default);
    }
}

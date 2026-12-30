using Clinics_Management_System.DTOs.Appointment;

namespace Clinics_Management_System.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDto?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<AppointmentDto>> GetAllWithDetailsAsyncBySearch(AppointmentSearchQueryParams queryParams,CancellationToken ct = default);
        Task<AppointmentDto> AddAsync(CreateAppointmentDto dto, CancellationToken ct = default);
        Task<bool> CancelAsync(int id, CancellationToken ct = default);
        Task<bool> CompleteAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<AppointmentDto>> GetByPatientIdAsync(int patientId, CancellationToken ct = default);
    }
}

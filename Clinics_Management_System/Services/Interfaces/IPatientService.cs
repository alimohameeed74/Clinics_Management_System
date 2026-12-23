using Clinics_Management_System.DTOs.Patient;

namespace Clinics_Management_System.Services.Interfaces
{
    public interface IPatientService
    {

        Task<IEnumerable<PatientDto>> GellAllAsync(CancellationToken ct = default);
        Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<PatientDto> AddAsync(CreatePatientDto dto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}

using Clinics_Management_System.DTOs.Clinic;

namespace Clinics_Management_System.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ClinicDto> AddAsync(CreateClinicDto entity, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateClinicDto entity , CancellationToken ct = default);
        Task<bool> UpdateStatusAsync(int id, UpdateClinicStatusDto status , CancellationToken ct = default);
    }
}

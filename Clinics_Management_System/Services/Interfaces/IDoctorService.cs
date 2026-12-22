using Clinics_Management_System.DTOs.Doctor;

namespace Clinics_Management_System.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDto> AddAsync(CreateDoctorDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
    }
}

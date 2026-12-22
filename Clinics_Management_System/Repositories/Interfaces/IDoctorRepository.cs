using Clinics_Management_System.Entities;

namespace Clinics_Management_System.Repositories.Interfaces
{
    public interface IDoctorRepository:IGenericRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinics(CancellationToken ct =default);
        Task<Doctor?> GetByIdWithClinic(int id, CancellationToken ct= default);
    }
}

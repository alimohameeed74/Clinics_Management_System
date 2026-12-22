using Clinics_Management_System.Contexts;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinics_Management_System.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {

        public DoctorRepository(AppDbContext dbContext):base(dbContext)
        {
            
        }
        public async Task<IEnumerable<Doctor>> GetAllWithClinics(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().Include(d => d.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinic(int id, CancellationToken ct = default)
        {
            var doctor = await _set.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id);
            return doctor;
        }
    }
}

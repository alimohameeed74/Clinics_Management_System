using Clinics_Management_System.Contexts;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Clinics_Management_System.DTOs.Appointment;

namespace Clinics_Management_System.Repositories.Classes
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {

        public AppointmentRepository(AppDbContext dbContext):base(dbContext)
        {
            
        }
        public async Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
            return await _set.Include(a => a.Patient)
                .Include(a => a.Doctor).ThenInclude(a => a.Clinic)
                .FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
        {
            return await _set.AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ThenInclude(a => a.Clinic)
                .Where(a => a.PatientId == patientId).ToListAsync(ct);  
        }

        public Task<bool> IsDoctorHasOverlap(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(
                a => a.DoctorId == doctorId &&
                a.AppointmentStatus == AppointmentStatus.Scheduled &&
                a.EndTime > start &&
                a.StartTime < end
                , ct);
        }
        public Task<bool> IsPatientHasOverlap(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(
                a => a.PatientId == patientId &&
                a.AppointmentStatus == AppointmentStatus.Scheduled &&
                a.EndTime > start &&
                a.StartTime < end
                , ct);
        }

        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query = _set.Include(a => a.Patient)
                .Include(a => a.Doctor).ThenInclude(d => d.Clinic).AsNoTracking();

            if (doctorId is not null)
                query = query.Where(a => a.DoctorId == doctorId);

            if (date is not null)
            {
     
                var from = date.Value.ToDateTime(TimeOnly.MinValue); 
                var to = from.AddDays(1);                           

                query = query.Where(a => a.StartTime >= from && a.StartTime < to);
            }

            return await query.OrderBy(a => a.StartTime).ToListAsync(ct);
        }
    }
}

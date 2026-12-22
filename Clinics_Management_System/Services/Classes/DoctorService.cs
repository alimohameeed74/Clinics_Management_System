using AutoMapper;
using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Interfaces;

namespace Clinics_Management_System.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<DoctorDto> AddAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            // check for phone and email
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            doctor = await _doctorRepository.GetByIdWithClinic(doctor.Id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            return await _doctorRepository.DeleteAsync(doctor, ct) > 0;

        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinics(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinic(id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            // check for phone and email
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            _mapper.Map(dto,doctor);
            return await _doctorRepository.UpdateAsync(doctor, ct) > 0;
        }
    }
}

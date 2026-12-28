using AutoMapper;
using Clinics_Management_System.DTOs.Patient;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Exceptions;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Interfaces;

namespace Clinics_Management_System.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepository;

        public PatientService(IGenericRepository<Patient> patientRepository,
            IMapper mapper,
            IAppointmentRepository appointmentRepository)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
            _appointmentRepository = appointmentRepository;
        }
        public async Task<PatientDto> AddAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone ))
            {
                throw new ConflictException($"Can not create patient with duplicated phone : {dto.Phone}");
            }

            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient, ct);
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id,ct);
            if (patient is null) return false;
            if(await _appointmentRepository.AnyAsync(a=> a.PatientId == id, ct))
            {
                throw new ConflictException("Cannot delete this patient because they have existing appointments.");
            }
            return await _patientRepository.DeleteAsync(patient, ct) > 0;
        }

        public async Task<IEnumerable<PatientDto>> GellAllAsync(CancellationToken ct = default)
        {
            var patients =  await _patientRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {

            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if (patient is null) return false;

            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id))
            {
                throw new ConflictException($"Can not update patient with duplicated phone : {dto.Phone}");
            }



            _mapper.Map(dto, patient);
            return await _patientRepository.UpdateAsync(patient, ct) > 0;
        }
    }
}

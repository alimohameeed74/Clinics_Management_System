using AutoMapper;
using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Exceptions;
using Clinics_Management_System.Repositories.Classes;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Interfaces;

namespace Clinics_Management_System.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepository;

        public DoctorService(IDoctorRepository doctorRepository,
            IGenericRepository<Clinic> clinicRepository, 
            IMapper mapper,
            IAppointmentRepository appointmentRepository)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
            _appointmentRepository = appointmentRepository;
        }
        public async Task<DoctorDto> AddAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if(clinic is null)
            {
                throw new BadRequestException($"clinic with id: {dto.ClinicId} is not found");
            }

            if (!clinic.IsActive)
            {
                throw new ConflictException($"clinic with id: {dto.ClinicId} is not active");

            }


            // check for phone and email
            if (await _doctorRepository.AnyAsync(d=> d.Email == dto.Email , ct))
            {
                throw new ConflictException($"Can not create doctor with duplicated email : {dto.Email}");

            }
            if(await _doctorRepository.AnyAsync(d=> d.Phone == dto.Phone , ct))
            {
                throw new ConflictException($"Can not create doctor with duplicated phone : {dto.Phone}");

            }
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            doctor = await _doctorRepository.GetByIdWithClinic(doctor.Id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            if (await _appointmentRepository.AnyAsync(a => a.DoctorId == id, ct))
            {
                throw new ConflictException("Cannot delete this doctor because they have existing appointments.");
            }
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
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;


            if (!await _clinicRepository.AnyAsync(c => c.Id == dto.ClinicId))
            {
                throw new NotFoundException("clinic not found");
            }
            // check for phone and email
            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email && d.Id != id, ct))
            {
                throw new ConflictException($"Can not update doctor with duplicated email : {dto.Email}");

            }
            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone && d.Id != id, ct))
            {
                throw new ConflictException($"Can not update doctor with duplicated phone : {dto.Phone}");

            }



      
            _mapper.Map(dto,doctor);
            return await _doctorRepository.UpdateAsync(doctor, ct) > 0;
        }
    }
}

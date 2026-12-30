using AutoMapper;
using Clinics_Management_System.DTOs.Appointment;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Exceptions;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Interfaces;

namespace Clinics_Management_System.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IMapper _mapper;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IHolidayService _holidayService;

        public AppointmentService(
            IMapper mapper,
            IDoctorRepository doctorRepository,
            IGenericRepository<Patient> patientRepository,
            IAppointmentRepository appointmentRepository,
            IHolidayService holidayService)
        {
            _mapper = mapper;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
            _holidayService = holidayService;
        }
        public async Task<AppointmentDto> AddAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {

            //Doctor must exist
            var doctor = await _doctorRepository.GetByIdWithClinic(dto.DoctorId, ct);
            if (doctor is null)
            {
                throw new BadRequestException($"Doctor with id : {dto.DoctorId} does not exist");
            }

            //Patient must exist
            if(!await _patientRepository.AnyAsync(p => p.Id == dto.PatientId))
            {
                throw new BadRequestException($"Patient with id : {dto.PatientId} does not exist");
            }


            //Doctor's clinic must be active
            if (!doctor.Clinic.IsActive)
            {
                throw new ConflictException($"Clinic with name : {doctor.Clinic.Name} is not active");
            }

            if(await _holidayService.IsPublicHoliday(DateOnly.FromDateTime(dto.StartTime), ct)){
                throw new ConflictException("The clinic is closed on public holidays");
            }

            //Doctor must be free in this time slot
            //start time : 10:00 , DurationMinutes --> 30 mins , end time : 10:30
            var end = dto.StartTime.AddMinutes(dto.Duration);
            if (await _appointmentRepository.IsDoctorHasOverlap(dto.DoctorId, dto.StartTime, end, ct)){
                throw new ConflictException($"The doctor with id: {dto.DoctorId} already has an appointment at this time");

            }
            if (await _appointmentRepository.IsPatientHasOverlap(dto.PatientId, dto.StartTime, end, ct)){
                throw new ConflictException($"The patient with id: {dto.PatientId} already has an appointment at this time");

            }
            var appointment = _mapper.Map<Appointment>(dto);

            await _appointmentRepository.AddAsync(appointment, ct);

            appointment = await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, ct);
            return _mapper.Map<AppointmentDto>(appointment);

        }

        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id, ct);
            if (appointment is null) return false;

            if(appointment.AppointmentStatus != Entities.Enums.AppointmentStatus.Scheduled)
            {
                throw new ConflictException($"The appointment is already {appointment.AppointmentStatus} and can not be cancelled");

            }

            if (appointment.StartTime <= DateTime.Now)
            {
                throw new ConflictException($"The appointment has already started and can not be cancelled");

            }

            appointment.AppointmentStatus = Entities.Enums.AppointmentStatus.Cancelled;
            var result = await _appointmentRepository.UpdateAsync(appointment, ct) > 0;
            return result;

           
        }

        public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id, ct);
            if (appointment is null) return false;

            if(appointment.AppointmentStatus != Entities.Enums.AppointmentStatus.Scheduled)
            {
                throw new ConflictException($"The appointment is already {appointment.AppointmentStatus} and can not be completed");
            }
            if (appointment.StartTime > DateTime.Now)
            {
                throw new ConflictException("The appointment has not started yet and cannot be completed");
            }

            appointment.AppointmentStatus = Entities.Enums.AppointmentStatus.Completed;
            var result = await _appointmentRepository.UpdateAsync(appointment, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllWithDetailsAsyncBySearch(AppointmentSearchQueryParams queryParams, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.SearchAsync(queryParams.DoctorId, queryParams.Date, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }

        public async Task<AppointmentDto?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
            if (appointment is null) return null;
            return _mapper.Map<AppointmentDto>(appointment);
        }

        public async Task<IEnumerable<AppointmentDto>> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
        {
            if(!await _patientRepository.AnyAsync(p => p.Id == patientId, ct))
            {
                throw new NotFoundException("Patient not found");
            }
            var appointments = await _appointmentRepository.GetByPatientIdAsync(patientId, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
    }
}

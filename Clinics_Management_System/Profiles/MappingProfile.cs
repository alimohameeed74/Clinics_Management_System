
using AutoMapper;
using Clinics_Management_System.DTOs.Appointment;
using Clinics_Management_System.DTOs.Clinic;
using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.DTOs.Patient;
using Clinics_Management_System.Entities;

namespace Clinics_Management_System.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            ClinicMapping();
            DoctorMapping();
            PatientMapping();
            AppointmentMapping();
        }
        private void ClinicMapping()
        {
            CreateMap<Clinic,ClinicDto>();
            CreateMap<CreateClinicDto,Clinic>();
            CreateMap<UpdateClinicDto,Clinic>();
        }
        private void DoctorMapping()
        {
            CreateMap<Doctor, DoctorDto>();
            CreateMap<Clinic,DoctorClinicDto>();
            CreateMap<CreateDoctorDto,Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
        private void PatientMapping()
        {
            CreateMap<Patient,PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }
        private void AppointmentMapping()
        {
            CreateMap<Patient, AppointmentPatientDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));
            CreateMap<Appointment, AppointmentDto>();
            CreateMap<CreateAppointmentDto, Appointment>()
                .ForMember(dest => dest.EndTime,
                opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.Duration)));
                
        }
    }


}

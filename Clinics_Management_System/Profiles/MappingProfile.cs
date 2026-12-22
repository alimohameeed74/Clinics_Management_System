
using AutoMapper;
using Clinics_Management_System.DTOs.Clinic;
using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.Entities;

namespace Clinics_Management_System.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            ClinicMapping();
            DoctorMapping();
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
    }


}

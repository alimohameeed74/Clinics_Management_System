
using AutoMapper;
using Clinics_Management_System.DTOs.Clinic;
using Clinics_Management_System.Entities;

namespace Clinics_Management_System.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            ClinicMapping();
        }
        private void ClinicMapping()
        {
            CreateMap<Clinic,ClinicDto>();
            CreateMap<CreateClinicDto,Clinic>();
            CreateMap<UpdateClinicDto,Clinic>();
        }
    }


}

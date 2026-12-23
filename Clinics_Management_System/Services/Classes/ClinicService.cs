using AutoMapper;
using Clinics_Management_System.DTOs.Clinic;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Exceptions;
using Clinics_Management_System.Repositories.Interfaces;
using Clinics_Management_System.Services.Interfaces;

namespace Clinics_Management_System.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository,
            IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }
        public async Task<ClinicDto> AddAsync(CreateClinicDto entity, CancellationToken ct = default)
        {
            if(await _clinicRepository.AnyAsync(c => c.Name == entity.Name, ct))
            {
                throw new ConflictException($"Can not create clinic with duplicated name : {entity.Name}");
            }
            var mapper = _mapper.Map<Clinic>(entity);
            await _clinicRepository.AddAsync(mapper, ct);
            return _mapper.Map<ClinicDto>(mapper);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id);
            if (clinic is null) return false;
            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto entity, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            if (await _clinicRepository.AnyAsync(c => c.Name == entity.Name && c.Id != id, ct))
                throw new ConflictException($"Can not update clinic with duplicated name : {entity.Name}");


            _mapper.Map(entity,clinic);
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<bool> UpdateStatusAsync(int id, UpdateClinicStatusDto status, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            clinic.IsActive = status.isActive;
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }
    }
}

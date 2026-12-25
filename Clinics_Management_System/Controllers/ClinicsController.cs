using Clinics_Management_System.DTOs.Clinic;
using Clinics_Management_System.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Clinics_Management_System.Controllers
{
  
    public class ClinicsController : ApiBaseController
    {
        private readonly IClinicService _clinicService;
        private readonly IValidator<CreateClinicDto> _createValidator;
        private readonly IValidator<UpdateClinicDto> _updateValidator;

        public ClinicsController(IClinicService clinicService,
            IValidator<CreateClinicDto> createValidator, 
            IValidator<UpdateClinicDto> updateValidator)
        {
            _clinicService = clinicService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GellAll(CancellationToken ct)
        {
            return Ok(await _clinicService.GetAllAsync(ct));
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClinicDto),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
        {

            var result = await _createValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));



            var clinic = await _clinicService.AddAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }


        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
        {
            var result_ = await _updateValidator.ValidateAsync(dto, ct);
            if (!result_.IsValid)
                return ValidationProblem(ToModelState(result_));




            var result = await _clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }


        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateStatus(int id, UpdateClinicStatusDto dto , CancellationToken ct)
        {
            var result = await _clinicService.UpdateStatusAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }


        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var result = await _clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }


    }
}

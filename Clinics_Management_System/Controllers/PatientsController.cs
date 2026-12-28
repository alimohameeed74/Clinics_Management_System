using Clinics_Management_System.DTOs.Appointment;
using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.DTOs.Patient;
using Clinics_Management_System.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinics_Management_System.Controllers
{

    public class PatientsController : ApiBaseController
    {
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;
        private readonly IValidator<CreatePatientDto> _createValidator;
        private readonly IValidator<UpdatePatientDto> _updateValidator;

        public PatientsController(IPatientService patientService,
            IAppointmentService appointmentService,
            IValidator<CreatePatientDto> createValidator,
            IValidator<UpdatePatientDto> updateValidator)
        {
            _patientService = patientService;
            _appointmentService = appointmentService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GellAll(CancellationToken ct)
        {
            var patietns = await _patientService.GellAllAsync(ct);
            return Ok(patietns);
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);
        }


        [HttpPost]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var patient = await _patientService.AddAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _patientService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }


        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update (int id,UpdatePatientDto dto, CancellationToken ct)
        {
            var result_ = await _updateValidator.ValidateAsync(dto, ct);
            if (!result_.IsValid)
                return ValidationProblem(ToModelState(result_));




            var result = await _patientService.UpdateAsync(id, dto , ct);
            return result ? NoContent() : NotFound();
        }

        [HttpGet("{id:int}/appointments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GellAllAppointments(int id, CancellationToken ct)
        {
            var appointments = await _appointmentService.GetByPatientIdAsync(id, ct);
            return Ok(appointments);
        }
    }
}

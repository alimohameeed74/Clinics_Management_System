using Clinics_Management_System.DTOs.Appointment;
using Clinics_Management_System.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Clinics_Management_System.Controllers
{

    public class AppointmentsController : ApiBaseController
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IValidator<CreateAppointmentDto> _createValidator;

        public AppointmentsController(IAppointmentService appointmentService,
            IValidator<CreateAppointmentDto> createValidator)

        {
            _appointmentService = appointmentService;
            _createValidator = createValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GellAll([FromQuery] AppointmentSearchQueryParams query, CancellationToken ct)
        {
            var appointments = await _appointmentService.GetAllWithDetailsAsyncBySearch(query, ct);
            return Ok(appointments);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
        {
            var appointment = await _appointmentService.GetByIdWithDetailsAsync(id, ct);
            return appointment is null ? NotFound() : Ok(appointment);
        }

        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await _appointmentService.CancelAsync(id, ct);
            return result ? NoContent() : NotFound();
        }


        [HttpPost("{id:int}/complete")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> Complete(int id, CancellationToken ct)
        {
            var result = await _appointmentService.CompleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AppointmentDto>> Create (CreateAppointmentDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
            {
                return ValidationProblem(ToModelState(result));
            }

            var appointment = await _appointmentService.AddAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }

    }
}

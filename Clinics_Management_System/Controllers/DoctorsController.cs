using Clinics_Management_System.DTOs.Doctor;
using Clinics_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clinics_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status500InternalServerError)]
    public class DoctorsController : ControllerBase

    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
           _doctorService = doctorService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GellAll(CancellationToken ct)
        {
            var doctors = await _doctorService.GetAllAsync(ct);
            return Ok(doctors);
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }


        [HttpPost]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto , CancellationToken ct)
        {
            var doctor = await _doctorService.AddAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var result = await _doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }


        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto , CancellationToken ct)
        {
            var result = await _doctorService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }
    }
}

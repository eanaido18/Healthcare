using Healthcare.Application.Contracts;
using Healthcare.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.Web.Controllers
{
    [ApiController]
    [Route("appointments")]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _service;

        public AppointmentsController(AppointmentService service)
        {
            _service = service;
        }

        /// <summary>
        /// Create an appointment
        /// </summary>
        /// <remarks>
        /// Prevents overlapping appointments and enforces slot rounding.
        /// </remarks>
        [HttpPost("appointments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        
        public async Task<IActionResult> CreateAppointments(CreateAppointmentRequest req)
        {
            var id = await _service.CreateAsync(req);
            //return CreatedAtAction(nameof(CreateAppointments), new { id }, null);
            return Ok();
        }


        [HttpPost("{id}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _service.CancelAsync(id);
                return Ok("slot kembali tersedia");
            }
            catch (BadRequestException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }

}

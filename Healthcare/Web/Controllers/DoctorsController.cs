using Microsoft.AspNetCore.Mvc;

namespace Healthcare.Controllers
{
    [ApiController]
    [Route("doctors")]
    public class DoctorsController : ControllerBase
    {
        private readonly AvailabilityService _service;

        public DoctorsController(AvailabilityService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get available appointment slots for a doctor
        /// </summary>
        /// <param name="id">Doctor ID</param>
        /// <param name="from">Start date time</param>
        /// <param name="to">End date time</param>
        /// <param name="slot">Slot duration in minutes (15,30,60)</param>
        /// <returns>List of available slots</returns>
        [HttpGet("{id}/availability")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAvailability(
        int id,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int slot = 30)
            {
            if (from == default || to == default)
                return BadRequest("from and to are required");

            if (from >= to)
                return BadRequest("from must be before to");

            if (slot != 15 && slot != 30 && slot != 60)
                return BadRequest("Slot must be 15, 30, or 60 minutes");

            var result = await _service.GetAvailabilityAsync(id, from, to, slot);

            return Ok(result);
        }

    }

}

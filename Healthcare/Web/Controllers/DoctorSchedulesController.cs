using Healthcare.Application.Contracts;
using Healthcare.Application.Services;
using Healthcare.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.Controllers
{
    [ApiController]
    [Route("doctors/{doctorId}/schedules")]
    public class DoctorSchedulesController : ControllerBase
    {
        private readonly DoctorScheduleService _service;

        public DoctorSchedulesController(DoctorScheduleService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchedules(
            int doctorId,
            [FromBody] CreateDoctorScheduleRequest req)
        {
            try
            {
                var id = await _service.CreateAsync(doctorId, req);
                return CreatedAtAction(nameof(CreateSchedules), new { doctorId, id }, null);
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

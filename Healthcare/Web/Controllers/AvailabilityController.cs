using Microsoft.AspNetCore.Mvc;

namespace Healthcare.Web.Controllers
{
    //[ApiController]
    //[Route("doctors")]
    //public class AvailabilityController : ControllerBase
    //{
    //    private readonly AvailabilityService _service;

    //    public AvailabilityController(AvailabilityService service)
    //    {
    //        _service = service;
    //    }

    //    /// <summary>
    //    /// Get doctor availability for a specific date
    //    /// </summary>
    //    /// <param name="id">Doctor Id</param>
    //    /// <param name="date">Date (yyyy-MM-dd)</param>
    //    /// <param name="slot">Slot duration (15, 30, 60)</param>
    //    [HttpGet("{id}/availability")]
    //    public async Task<IActionResult> GetAvailability(
    //        int id,
    //        [FromQuery] DateTime date,
    //        [FromQuery] int slot = 30)
    //    {
    //        if (date == default)
    //            return BadRequest("Date is required");

    //        if (slot != 15 && slot != 30 && slot != 60)
    //            return BadRequest("Slot must be 15, 30, or 60 minutes");

    //        var result = await _service.GetAvailabilityAsync(id, date, slot);

    //        return Ok(result);
    //    }
    //}
}

using E_Commerce.Services;
using ECommerce.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;

    public OrdersController(OrderService service)
    {
        _service = service;
    }

    /// <summary>
    /// Create new order & reserve inventory
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
    {
        var id = await _service.CreateAsync(req);
        return CreatedAtAction(nameof(Create), new { id }, null);
    }


    /// <summary>
    /// Pay order (idempotent)
    /// </summary>
    [HttpPost("{id}/pay")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Pay(
        Guid id,
        PayOrderRequest req)
    {
        await _service.PayAsync(id, req.PaymentExternalId);
        return Ok();
    }

    /// <summary>
    /// Cancel order if allowed
    /// </summary>
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _service.CancelAsync(id);
        return Ok();
    }
}

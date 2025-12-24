using E_Commerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers;

[ApiController]
[Route("inventory")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _service;

    public InventoryController(InventoryService service)
    {
        _service = service;
    }

    /// <summary>
    /// Get inventory by SKU
    /// </summary>
    [HttpGet("{sku}")]
    public async Task<IActionResult> Get(string sku)
    {
        var result = await _service.GetAsync(sku);
        return Ok(result);
    }
}

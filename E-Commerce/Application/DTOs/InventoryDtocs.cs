namespace ECommerce.Application.DTOs;

public class InventoryDto
{
    public string Sku { get; set; } = null!;
    public int ActualQty { get; set; }
    public int ReservedQty { get; set; }
    public int AvailableQty => ActualQty - ReservedQty;
}

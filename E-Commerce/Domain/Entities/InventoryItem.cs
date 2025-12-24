namespace E_Commerce.Domain.Entities;

public class InventoryItem
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = default!;

    public int ActualQty { get; set; }
    public int ReservedQty { get; set; }

    // 👉 Anti oversell
    public byte[] RowVersion { get; set; } = default!;
}

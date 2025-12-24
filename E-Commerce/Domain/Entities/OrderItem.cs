namespace E_Commerce.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = default!;

    public string Sku { get; set; } = default!;

    public int Qty { get; set; }   // ⬅️ SAMA DENGAN DB
    //public decimal Price { get; set; }
}

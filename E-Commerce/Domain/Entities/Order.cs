using E_Commerce.Domain.Entities;

public enum OrderStatus
{
    PLACED,
    PAID,
    SHIPPED,
    CANCELLED
}

public class Order
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = default!;

    public OrderStatus Status { get; set; } = OrderStatus.PLACED;

    public DateTime CreatedAt { get; set; }

    public string? PaymentExternalId { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}



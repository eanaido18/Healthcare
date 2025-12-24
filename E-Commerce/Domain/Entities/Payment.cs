namespace E_Commerce.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }

    public string ExternalId { get; set; } = default!;
    public DateTime PaidAt { get; set; }
}

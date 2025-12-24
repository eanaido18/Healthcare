using E_Commerce.Application.DTOs;

namespace ECommerce.Application.DTOs;

public class CreateOrderRequest
{
    public string UserId { get; set; } = null!;
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

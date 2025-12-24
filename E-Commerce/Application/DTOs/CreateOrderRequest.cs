using E_Commerce.Application.DTOs;

namespace ECommerce.Application.DTOs;

public class CreateOrderRequest
{
    public Guid UserId { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}
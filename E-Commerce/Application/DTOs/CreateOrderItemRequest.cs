namespace E_Commerce.Application.DTOs
{
    public class CreateOrderItemRequest
    {
        public string Sku { get; set; } = default!;
        public int Qty { get; set; }
    }
}

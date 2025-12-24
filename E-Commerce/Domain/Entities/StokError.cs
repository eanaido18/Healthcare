namespace E_Commerce.Domain.Entities
{
    public record StockError(
    string Sku,
    int Available,
    int Requested,
    string Reason
);
}

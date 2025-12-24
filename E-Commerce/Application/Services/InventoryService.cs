using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Exceptions;
using E_Commerce.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Services;

public class InventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task ReserveAsync(string sku, int qty)
    {
        var item = await _db.Inventories
            .SingleOrDefaultAsync(x => x.Sku == sku)
            ?? throw new BadRequestException($"SKU {sku} not found");

        if (item.ActualQty - item.ReservedQty < qty)
            throw new BadRequestException($"Insufficient stock for {sku}");

        item.ReservedQty += qty;
        await _db.SaveChangesAsync();
    }

    public async Task CommitAsync(string sku, int qty)
    {
        var item = await _db.Inventories.SingleAsync(x => x.Sku == sku);

        item.ReservedQty -= qty;
        item.ActualQty -= qty;

        await _db.SaveChangesAsync();
    }

    public async Task ReleaseAsync(string sku, int qty)
    {
        var item = await _db.Inventories.SingleAsync(x => x.Sku == sku);
        item.ReservedQty -= qty;
        await _db.SaveChangesAsync();
    }

    public async Task<InventoryItem> GetAsync(string sku)
    {
        return await _db.Inventories
            .SingleAsync(x => x.Sku == sku);
    }
}

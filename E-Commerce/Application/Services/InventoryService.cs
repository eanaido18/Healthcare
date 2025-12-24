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

        var available = item.ActualQty - item.ReservedQty;
        if (available < qty)
            throw new BadRequestException($"Insufficient stock for {sku}");

        try
        {
            item.ReservedQty += qty;
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                $"Stock conflict detected for SKU {sku}, please retry"
            );
        }
    }

    public async Task CommitAsync(string sku, int qty)
    {
        var item = await _db.Inventories
            .SingleOrDefaultAsync(x => x.Sku == sku)
            ?? throw new BadRequestException($"SKU {sku} not found");

        if (item.ReservedQty < qty)
            throw new ConflictException(
                $"Reserved stock inconsistency for {sku}"
            );

        item.ReservedQty -= qty;
        item.ActualQty -= qty;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                $"Stock commit conflict for {sku}, please retry"
            );
        }
    }

    public async Task ReleaseAsync(string sku, int qty)
    {
        var item = await _db.Inventories
            .SingleOrDefaultAsync(x => x.Sku == sku)
            ?? throw new BadRequestException($"SKU {sku} not found");

        if (item.ReservedQty < qty)
            throw new ConflictException(
                $"Release exceeds reserved stock for {sku}"
            );

        item.ReservedQty -= qty;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                $"Stock release conflict for {sku}, please retry"
            );
        }
    }

    public async Task<InventoryItem> GetAsync(string sku)
    {
        return await _db.Inventories
            .SingleAsync(x => x.Sku == sku);
    }

    public async Task<List<StockError>> ValidateAvailabilityAsync(
    IEnumerable<(string sku, int qty)> items)
    {
        var skus = items.Select(x => x.sku).ToList();

        var inventories = await _db.Inventories
            .Where(x => skus.Contains(x.Sku))
            .ToListAsync();

        var errors = new List<StockError>();

        foreach (var (sku, qty) in items)
        {
            var inv = inventories.SingleOrDefault(x => x.Sku == sku);
            if (inv == null)
            {
                errors.Add(new StockError(sku, 0, qty, "SKU not found"));
                continue;
            }

            var available = inv.ActualQty - inv.ReservedQty;
            if (available < qty)
            {
                errors.Add(new StockError(sku, available, qty, "Insufficient stock"));
            }
        }

        return errors;
    }

}

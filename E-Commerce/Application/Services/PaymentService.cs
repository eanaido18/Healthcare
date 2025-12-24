using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Events;
using E_Commerce.Domain.Exceptions;
using E_Commerce.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Services;

public class PaymentService
{
    private readonly AppDbContext _db;
    private readonly InventoryService _inventory;
    private readonly IEventPublisher _events;

    public PaymentService(
        AppDbContext db,
        InventoryService inventory,
        IEventPublisher events)
    {
        _db = db;
        _inventory = inventory;
        _events = events;
    }

    public async Task PayAsync(Guid orderId, string externalId)
    {
        // 1️⃣ Idempotency check
        var exists = await _db.Payments
            .AnyAsync(p => p.ExternalId == externalId);

        if (exists)
            return; // idempotent OK

        using var tx = await _db.Database.BeginTransactionAsync();

        // 2️⃣ Load order
        var order = await _db.Orders
            .Include(o => o.Items)
            .SingleOrDefaultAsync(o => o.Id == orderId)
            ?? throw new BadRequestException("Order not found");

        if (order.Status != OrderStatus.PLACED)
            throw new ConflictException("Order not payable");

        // 3️⃣ Commit inventory
        foreach (var item in order.Items)
            await _inventory.CommitAsync(item.Sku, item.Quantity); // ✅ Qty

        // 4️⃣ Update order
        order.Status = OrderStatus.PAID;
        order.PaymentExternalId = externalId;

        // 5️⃣ Persist payment
        _db.Payments.Add(new Payment
        {
            OrderId = orderId,
            ExternalId = externalId,
            PaidAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        // 6️⃣ Publish event
        _events.Publish(new OrderPaidEvent(orderId));
    }
}

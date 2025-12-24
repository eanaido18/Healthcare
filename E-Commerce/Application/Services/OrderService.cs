using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Events;
using E_Commerce.Domain.Exceptions;
using E_Commerce.Infrastructure;
using ECommerce.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Services;

public class OrderService
{
    private readonly AppDbContext _db;
    private readonly InventoryService _inventory;
    private readonly IEventPublisher _events;

    public OrderService(
        AppDbContext db,
        InventoryService inventory,
        IEventPublisher events)
    {
        _db = db;
        _inventory = inventory;
        _events = events;
    }

    public async Task<Guid> CreateAsync(CreateOrderRequest req)
    {
        var validationErrors = await _inventory.ValidateAvailabilityAsync(
            req.Items.Select(i => (i.Sku, i.Qty))
        );

        if (validationErrors.Any())
            throw new ValidationExceptionOrder(validationErrors);

        using var tx = await _db.Database.BeginTransactionAsync();

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = req.UserId,
            Status = OrderStatus.PLACED
        };

        _db.Orders.Add(order);

        foreach (var item in req.Items)
        {
            await _inventory.ReserveAsync(item.Sku, item.Qty);

            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Sku = item.Sku,
                Qty = item.Qty
            });
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return order.Id;
    }


    private async Task<Guid> CreateInternalAsync(CreateOrderRequest req)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = req.UserId,
            Status = OrderStatus.PLACED,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in req.Items)
        {
            await _inventory.ReserveAsync(item.Sku, item.Qty);

            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Sku = item.Sku,
                Qty = item.Qty
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return order.Id;
    }

    public async Task PayAsync(Guid orderId, string externalId)
    {
        if (await _db.Payments.AnyAsync(p => p.ExternalId == externalId))
            return; // idempotent

        using var tx = await _db.Database.BeginTransactionAsync();

        var order = await _db.Orders
            .Include(o => o.Items)
            .SingleAsync(o => o.Id == orderId);

        if (order.Status != OrderStatus.PLACED)
            throw new ConflictException("Order not payable");

        foreach (var item in order.Items)
            await _inventory.CommitAsync(item.Sku, item.Qty);

        order.Status = OrderStatus.PAID;
        order.PaymentExternalId = externalId;

        _db.Payments.Add(new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            ExternalId = externalId,
            PaidAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        _events.Publish(new OrderPaidEvent(orderId));
    }

    public async Task CancelAsync(Guid orderId)
    {
        using var tx = await _db.Database.BeginTransactionAsync();

        var order = await _db.Orders
            .Include(o => o.Items)
            .SingleAsync(o => o.Id == orderId);

        if (order.Status != OrderStatus.PLACED)
            throw new ConflictException("Order cannot be cancelled");

        if (order.Status == OrderStatus.CANCELLED)
            return;

        foreach (var item in order.Items)
            await _inventory.ReleaseAsync(item.Sku, item.Qty);

        order.Status = OrderStatus.CANCELLED;

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        _events.Publish(new OrderCancelledEvent(orderId));
    }
}

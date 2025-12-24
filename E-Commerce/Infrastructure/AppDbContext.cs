using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<InventoryItem> Inventories => Set<InventoryItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Inventory SKU must be unique
        modelBuilder.Entity<InventoryItem>(e =>
        {
            e.HasIndex(x => x.Sku).IsUnique();

            e.Property(x => x.RowVersion)
             .IsRowVersion(); // 🔥 concurrency token
        });

        // Payment idempotency
        modelBuilder.Entity<Payment>()
            .HasIndex(x => x.ExternalId)
            .IsUnique();

        // Order → OrderItems
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId);

    }
}

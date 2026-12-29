using Microsoft.EntityFrameworkCore;

namespace EShopClaude.Ordering.Api;

public class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(order =>
        {
            order.Property(o => o.Total).HasPrecision(18, 2);
            order.OwnsMany(o => o.Lines, line =>
            {
                line.ToTable("OrderLines");
                line.Property(l => l.UnitPrice).HasPrecision(18, 2);
            });
        });
    }
}

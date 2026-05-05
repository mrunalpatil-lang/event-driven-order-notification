using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
        public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);

                entity.Property(o => o.CustomerEmail)
                      .IsRequired()
                      .HasMaxLength(256);

                entity.Property(o => o.ProductCode)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(o => o.Quantity)
                      .IsRequired();

                entity.Property(o => o.Status)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasIndex(o => o.CustomerEmail);
            });
        }
    }
}
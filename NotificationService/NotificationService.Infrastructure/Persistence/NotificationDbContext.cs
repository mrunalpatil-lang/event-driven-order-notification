using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence
{
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(
            DbContextOptions<NotificationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(n => n.Id);

                entity.Property(n => n.EventId)
                      .IsRequired();

                entity.Property(n => n.OrderId)
                      .IsRequired();

                entity.Property(n => n.Type)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(n => n.CreatedAt)
                      .IsRequired();

                entity.HasIndex(n => n.EventId)
                      .IsUnique();
            });
        }
    }
}
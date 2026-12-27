using KafkaLearning.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace KafkaLearning.Infrastructure.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(
            DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OutboxMessage> OutboxMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
                .Property(o => o.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.OrderStatusId)
                .HasDefaultValue(1);

            modelBuilder.Entity<Order>()
                .Property(o => o.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            modelBuilder.Entity<Order>()
                .Property(o => o.UpdatedAt)
                .IsRequired(false);

            modelBuilder.Entity<OutboxMessage>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.EventType)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.Payload)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(x => x.ErrorMessage)
                    .HasMaxLength(4000);

                entity.HasIndex(x => new
                {
                    x.ProcessedAt,
                    x.CreatedAt
                });
            });

        }
    }
}
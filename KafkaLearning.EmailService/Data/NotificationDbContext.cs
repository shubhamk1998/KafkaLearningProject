using KafkaLearning.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace KafkaLearning.EmailService.Data;

public class NotificationDbContext : DbContext
{
    public NotificationDbContext(
        DbContextOptions<NotificationDbContext> options)
        : base(options)
    {
    }

    public DbSet<EmailTemplate> EmailTemplates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmailTemplate>().HasData(
            new EmailTemplate
            {
                Id = 1,
                EventTypeId = 1,
                SubjectTemplate = "Order Confirmation - {{OrderId}}",
                BodyTemplate = """
                Hello {{CustomerName}},

                Your order {{OrderId}} has been created successfully.

                Order Amount: {{Amount}}

                Thank you for shopping with us.
                """,
                IsActive = true,
                CreatedAt = new DateTimeOffset(
                    2026, 12, 26, 0, 0, 0, TimeSpan.Zero)
            });
    }
}
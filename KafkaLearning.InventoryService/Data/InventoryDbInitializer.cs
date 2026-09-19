using KafkaLearning.InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace KafkaLearning.InventoryService.Data;

public static class InventoryDbInitializer
{
    public static void Initialize(InventoryDbContext dbContext)
    {
        dbContext.Database.Migrate();

        if (dbContext.InventoryItems.Any())
        {
            return;
        }

        dbContext.InventoryItems.AddRange(
            new InventoryItem
            {
                ProductId = 500,
                ProductName = "Laptop",
                AvailableQuantity = 10
            },
            new InventoryItem
            {
                ProductId = 501,
                ProductName = "Keyboard",
                AvailableQuantity = 20
            },
            new InventoryItem
            {
                ProductId = 502,
                ProductName = "Mouse",
                AvailableQuantity = 15
            });

        dbContext.SaveChanges();
    }
}
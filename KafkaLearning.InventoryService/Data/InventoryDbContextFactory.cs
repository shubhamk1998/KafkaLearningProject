using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace KafkaLearning.InventoryService.Data;

public class InventoryDbContextFactory
    : IDesignTimeDbContextFactory<InventoryDbContext>
{
    public InventoryDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<InventoryDbContextFactory>()
            .Build();

        var password = configuration["SqlServerPassword"];

        var optionsBuilder =
            new DbContextOptionsBuilder<InventoryDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;" +
            "Database=KafkaLearningInventory;" +
            "User Id=sa;" +
            $"Password={password};" +
            "TrustServerCertificate=True;");

        return new InventoryDbContext(optionsBuilder.Options);
    }
}
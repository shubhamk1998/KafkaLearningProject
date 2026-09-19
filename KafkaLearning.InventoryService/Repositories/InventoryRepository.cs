using KafkaLearning.InventoryService.Data;
using KafkaLearning.InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace KafkaLearning.InventoryService.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly InventoryDbContext _dbContext;

    public InventoryRepository(InventoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<InventoryItem?> GetByProductIdAsync(int productId)
    {
        return await _dbContext.InventoryItems
            .FirstOrDefaultAsync(x => x.ProductId == productId);
    }
    public async Task<bool> ReduceStockAsync(int productId, int quantity)
    {
        var item = await GetByProductIdAsync(productId);

        if (item == null)
            return false;

        if (item.AvailableQuantity < quantity)
            return false;

        item.AvailableQuantity -= quantity;

        await _dbContext.SaveChangesAsync();

        return true;
    }
}
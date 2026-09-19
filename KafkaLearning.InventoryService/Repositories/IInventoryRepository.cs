using KafkaLearning.InventoryService.Models;

namespace KafkaLearning.InventoryService.Repositories;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetByProductIdAsync(int productId);
    Task<bool> ReduceStockAsync(int productId, int quantity);
}
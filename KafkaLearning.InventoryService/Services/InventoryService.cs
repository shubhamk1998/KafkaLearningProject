using KafkaLearning.Contracts.Events;
using KafkaLearning.InventoryService.Repositories;

namespace KafkaLearning.InventoryService.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(
        IInventoryRepository inventoryRepository,
        ILogger<InventoryService> logger)
    {
        _inventoryRepository = inventoryRepository;
        _logger = logger;
    }

    public async Task ProcessOrderAsync(OrderCreatedEvent order)
    {
        var inventoryItem =
                            await _inventoryRepository.GetByProductIdAsync(order.ProductId);

        if (inventoryItem == null)
        {
            _logger.LogWarning(
                "Product {ProductId} not found in inventory.",
                order.ProductId);

            return;
        }

        var stockAvailable =
                            await _inventoryRepository.ReduceStockAsync(
                                order.ProductId,
                                order.Quantity);

        if (stockAvailable)
        {
            _logger.LogInformation(
                "Inventory updated successfully. " +
                "Product {ProductId}, Remaining Stock: {Stock}",
                inventoryItem.ProductId,
                inventoryItem.AvailableQuantity);
        }
        else
        {
            _logger.LogWarning(
                "Insufficient stock for Product {ProductId}. " +
                "Requested: {Requested}, Available: {Available}",
                order.ProductId,
                order.Quantity,
                inventoryItem.AvailableQuantity);
        }
    }
}
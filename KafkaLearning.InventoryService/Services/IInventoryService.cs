using KafkaLearning.Contracts.Events;

namespace KafkaLearning.InventoryService.Services;

public interface IInventoryService
{
    Task ProcessOrderAsync(OrderCreatedEvent order);
}
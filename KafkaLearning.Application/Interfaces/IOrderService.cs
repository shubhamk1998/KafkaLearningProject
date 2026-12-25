using KafkaLearning.Application.Models;

namespace KafkaLearning.Application.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Order order);
    }
}
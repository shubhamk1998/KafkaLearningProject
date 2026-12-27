using KafkaLearning.Application.Models;

namespace KafkaLearning.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateWithOutboxAsync(Order order);
    }
}
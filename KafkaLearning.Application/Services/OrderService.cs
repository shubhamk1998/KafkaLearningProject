using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;

namespace KafkaLearning.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderPublisher _orderPublisher;

        public OrderService(
            IOrderRepository orderRepository,
            IOrderPublisher orderPublisher)
        {
            _orderRepository = orderRepository;
            _orderPublisher = orderPublisher;
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            // Set initial order details
            order.OrderStatusId = 1;
            order.CreatedAt = DateTimeOffset.UtcNow;
            order.UpdatedAt = null;

            // Save order in SQL Server
            var createdOrder = await _orderRepository.CreateAsync(order);

            // Publish order event to Kafka
            await _orderPublisher.PublishAsync(createdOrder);

            return createdOrder;
        }
    }
}
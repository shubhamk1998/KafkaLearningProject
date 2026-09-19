using Confluent.Kafka;
using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using System.Text.Json;
using KafkaLearning.Contracts.Events;

namespace KafkaLearning.Infrastructure.Kafka
{
    public class KafkaOrderPublisher : IOrderPublisher
    {
        private readonly IProducer<Null, string> _producer;

        public KafkaOrderPublisher()
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            _producer = new ProducerBuilder<Null, string>(config)
                .Build();
        }

        public async Task PublishAsync(Order order)
        {
            var orderCreatedEvent = new OrderCreatedEvent
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                ProductId = order.ProductId,
                Quantity = order.Quantity,
                Amount = order.Amount
            };

            var jsonMessage = JsonSerializer.Serialize(orderCreatedEvent);

            await _producer.ProduceAsync(
                "orders",
                new Message<Null, string>
                {
                    Value = jsonMessage
                });
        }
    }
}
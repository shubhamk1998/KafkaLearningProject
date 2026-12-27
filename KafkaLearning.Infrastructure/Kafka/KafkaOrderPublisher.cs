using Confluent.Kafka;
using KafkaLearning.Application.Interfaces;
using System.Text;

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

            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task PublishAsync(string eventType, string payload)
        {
            var message = new Message<Null, string>
            {
                Value = payload,
                Headers = new Headers
                {
                    new Header(
                        "event-type",
                        Encoding.UTF8.GetBytes(eventType))
                }
            };

            await _producer.ProduceAsync("orders", message);
        }
    }
}
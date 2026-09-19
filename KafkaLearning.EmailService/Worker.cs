using Confluent.Kafka;
using KafkaLearning.Contracts.Events;
using System.Text.Json;

namespace KafkaLearning.EmailService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    private readonly IConsumer<Null, string> _consumer;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;

        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",

            GroupId = "email-service-group",

            AutoOffsetReset = AutoOffsetReset.Earliest,

            EnableAutoCommit = true
        };

        _consumer = new ConsumerBuilder<Null, string>(config)
            .Build();

        _consumer.Subscribe("orders");
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Email Service started.");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = _consumer.Consume(stoppingToken);

                if (result?.Message?.Value != null)
                {
                    var orderCreatedEvent =
                        JsonSerializer.Deserialize<OrderCreatedEvent>(
                            result.Message.Value);

                    if (orderCreatedEvent != null)
                    {
                        _logger.LogInformation(
                            "Email Service received Order {OrderId}. " +
                            "Customer: {CustomerId}, Amount: {Amount}",
                            orderCreatedEvent.OrderId,
                            orderCreatedEvent.CustomerId,
                            orderCreatedEvent.Amount);

                        // Later we will actually send an email.
                        _logger.LogInformation(
                            "Sending order confirmation email for Order {OrderId}",
                            orderCreatedEvent.OrderId);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Email Service stopping...");
        }
        finally
        {
            _consumer.Close();
        }
    }
}
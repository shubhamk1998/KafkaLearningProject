using Confluent.Kafka;
using KafkaLearning.Application.Models;
using KafkaLearning.Contracts.Events;
using System.Text.Json;

namespace KafkaLearning.Consumer;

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

            GroupId = "order-processing-group",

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
            "Kafka Consumer started.");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = _consumer.Consume(stoppingToken);

                if (result?.Message?.Value != null)
                {
                    var orderCreatedEvent =
                                JsonSerializer.Deserialize<OrderCreatedEvent>(result.Message.Value);

                    if (orderCreatedEvent != null)
                    {
                        _logger.LogInformation(
                            "Order received: {OrderId}, Customer: {CustomerId}, Product: {ProductId},  Amount: {Amount}",
                            orderCreatedEvent.OrderId,
                            orderCreatedEvent.CustomerId,
                            orderCreatedEvent.ProductId,
                            orderCreatedEvent.Amount);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Kafka Consumer stopping...");
        }
        finally
        {
            _consumer.Close();
        }
    }
}
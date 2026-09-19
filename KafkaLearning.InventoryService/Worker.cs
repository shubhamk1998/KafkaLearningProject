using Confluent.Kafka;
using KafkaLearning.Contracts.Events;
using System.Text.Json;
using KafkaLearning.InventoryService.Services;

namespace KafkaLearning.InventoryService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConsumer<Null, string> _consumer;
    private readonly IServiceScopeFactory _scopeFactory;
    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;

        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "inventory-service-group",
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
            "Inventory Service started.");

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
                            "Inventory received Order {OrderId}. " +
                            "Product: {ProductId}, Quantity: {Quantity}",
                            orderCreatedEvent.OrderId,
                            orderCreatedEvent.ProductId,
                            orderCreatedEvent.Quantity);

                        using var scope = _scopeFactory.CreateScope();

                        var inventoryService =
                            scope.ServiceProvider
                                .GetRequiredService<IInventoryService>();

                        await inventoryService.ProcessOrderAsync(orderCreatedEvent);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Inventory Service stopping...");
        }
        finally
        {
            _consumer.Close();
        }
    }
}
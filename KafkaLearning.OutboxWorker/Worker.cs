using KafkaLearning.Application.Interfaces;

namespace KafkaLearning.OutboxWorker;

public class Worker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOrderPublisher _orderPublisher;
    private readonly ILogger<Worker> _logger;

    public Worker(
        IServiceScopeFactory scopeFactory,
        IOrderPublisher orderPublisher,
        ILogger<Worker> logger)
    {
        _scopeFactory = scopeFactory;
        _orderPublisher = orderPublisher;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var repository = scope.ServiceProvider
                    .GetRequiredService<IOutboxRepository>();

                var messages =
                    await repository.GetPendingMessagesAsync(10);

                foreach (var message in messages)
                {
                    try
                    {
                        // Publish event to Kafka
                        await _orderPublisher.PublishAsync(
                            message.EventType,
                            message.Payload);

                        // Mark message as processed
                        await repository.MarkAsProcessedAsync(
                            message.Id);

                        _logger.LogInformation(
                            "Outbox message {MessageId} published successfully.",
                            message.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Failed to publish Outbox message {MessageId}.",
                            message.Id);

                        await repository.MarkAsFailedAsync(
                            message.Id,
                            ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred while processing Outbox messages.");
            }

            await Task.Delay(
                TimeSpan.FromSeconds(5),
                stoppingToken);
        }
    }
}
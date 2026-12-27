
using Confluent.Kafka;
using KafkaLearning.Contracts.Events;
using KafkaLearning.Application.Enums;
using KafkaLearning.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace KafkaLearning.EmailService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConsumer<Null, string> _consumer;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _configuration = configuration;

        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "email-service-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        _consumer = new ConsumerBuilder<Null, string>(config)
            .Build();

        _consumer.Subscribe("orders");
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Email Service started.");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = _consumer.Consume(stoppingToken);

                if (result?.Message?.Value == null)
                    continue;

                var orderCreatedEvent =
                    JsonSerializer.Deserialize<OrderCreatedEvent>(
                        result.Message.Value);

                if (orderCreatedEvent == null)
                    continue;

                _logger.LogInformation(
                    "Email Service received Order {OrderId}. Customer: {CustomerId}, Amount: {Amount}",
                    orderCreatedEvent.OrderId,
                    orderCreatedEvent.CustomerId,
                    orderCreatedEvent.Amount);

                using var scope = _scopeFactory.CreateScope();

                var repository = scope.ServiceProvider
                    .GetRequiredService<IEmailTemplateRepository>();

                var renderer = scope.ServiceProvider
                    .GetRequiredService<IEmailTemplateRenderer>();

                var eventTypeId =
                    (int)NotificationEventType.OrderCreated;

                var emailTemplate =
                    await repository.GetActiveTemplateAsync(eventTypeId);

                if (emailTemplate == null)
                {
                    _logger.LogWarning(
                        "No active email template found for EventTypeId {EventTypeId}",
                        eventTypeId);

                    continue;
                }

                var values = new Dictionary<string, string>
                {
                    ["OrderId"] = orderCreatedEvent.OrderId.ToString(),
                    ["CustomerName"] = "Customer",
                    ["Amount"] = orderCreatedEvent.Amount.ToString("0.00")
                };

                var subject = renderer.Render(
                    emailTemplate.SubjectTemplate, values);

                var body = renderer.Render(
                    emailTemplate.BodyTemplate, values);

                _logger.LogInformation(
                    "Email prepared for Order {OrderId}. Subject: {Subject}",
                    orderCreatedEvent.OrderId,
                    subject);

                _logger.LogInformation(
                    "Rendered Email Body:\n{Body}",
                    body);

                var recipientEmail =
    _configuration["EmailSettings:TestRecipientEmail"]
    ?? throw new InvalidOperationException(
        "Test recipient email is not configured.");

                var emailSender = scope.ServiceProvider
                    .GetRequiredService<IEmailSender>();

                await emailSender.SendEmailAsync(
                    recipientEmail,
                    subject,
                    body,
                    stoppingToken);

                _logger.LogInformation(
                    "Test email sent for Order {OrderId}",
                    orderCreatedEvent.OrderId);

                _consumer.Commit(result);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Email Service stopping...");
        }
        finally
        {
            _consumer.Close();
        }
    }
}
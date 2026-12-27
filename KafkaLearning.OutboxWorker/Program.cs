using KafkaLearning.Application.Interfaces;
using KafkaLearning.Infrastructure.Data;
using KafkaLearning.Infrastructure.Kafka;
using KafkaLearning.Infrastructure.Repositories;
using KafkaLearning.OutboxWorker;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// Read connection string
var connectionString =
    builder.Configuration.GetConnectionString("OrdersDb");

// Read SQL Server password from User Secrets
var password =
    builder.Configuration["SqlServerPassword"];

if (string.IsNullOrWhiteSpace(password))
{
    throw new InvalidOperationException(
        "SQL Server password is not configured.");
}

// Build secure connection string
var sqlConnectionString =
    new SqlConnectionStringBuilder(connectionString)
    {
        Password = password
    }.ConnectionString;

// Register DbContext
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(
        sqlConnectionString,
        sqlOptions =>
            sqlOptions.MigrationsAssembly("KafkaLearning.API")));

// Register repositories
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();

// Register Kafka publisher
builder.Services.AddSingleton<IOrderPublisher, KafkaOrderPublisher>();
builder.Services.AddHostedService<Worker>();
var host = builder.Build();

host.Run();
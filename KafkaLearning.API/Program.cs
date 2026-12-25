using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Services;
using KafkaLearning.Infrastructure.Data;
using KafkaLearning.Infrastructure.Kafka;
using KafkaLearning.Infrastructure.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IOrderPublisher, KafkaOrderPublisher>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionStringBuilder = new SqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("OrdersDb"))
{
    Password = builder.Configuration["SqlServerPassword"]
};

var connectionString = connectionStringBuilder.ConnectionString;

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

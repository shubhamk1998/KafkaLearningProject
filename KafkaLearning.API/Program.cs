using FluentValidation;
using KafkaLearning.API.Middleware;
using KafkaLearning.Application.DTOs;
using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Services;
using KafkaLearning.Application.Validators;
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
    options.UseSqlServer(
        connectionString,
        sqlOptions => sqlOptions.MigrationsAssembly("KafkaLearning.API")));

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IValidator<CreateOrderRequest>, CreateOrderRequestValidator>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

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

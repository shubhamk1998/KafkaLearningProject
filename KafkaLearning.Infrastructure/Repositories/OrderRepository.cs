using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using KafkaLearning.Contracts.Events;
using KafkaLearning.Infrastructure.Data;
using System.Text.Json;

namespace KafkaLearning.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _dbContext;

        public OrderRepository(OrderDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order> CreateWithOutboxAsync(Order order)
        {
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();

            try
            {
                _dbContext.Orders.Add(order);

                await _dbContext.SaveChangesAsync();

                var orderEvent = new OrderCreatedEvent
                {
                    OrderId = order.OrderId,
                    CustomerId = order.CustomerId,
                    ProductId = order.ProductId,
                    Quantity = order.Quantity,
                    Amount = order.Amount
                };

                var payload = JsonSerializer.Serialize(orderEvent);

                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    EventType = nameof(OrderCreatedEvent),
                    Payload = payload,
                    CreatedAt = DateTimeOffset.UtcNow,
                    RetryCount = 0
                };

                _dbContext.OutboxMessages.Add(outboxMessage);

                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using KafkaLearning.Infrastructure.Data;

namespace KafkaLearning.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _dbContext;

        public OrderRepository(OrderDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order> CreateAsync(Order order)
        {
            _dbContext.Orders.Add(order);

            await _dbContext.SaveChangesAsync();

            return order;
        }
    }
}
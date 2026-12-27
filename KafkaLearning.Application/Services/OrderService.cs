using KafkaLearning.Application.DTOs;
using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using FluentValidation;

namespace KafkaLearning.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IValidator<CreateOrderRequest> _validator;

        public OrderService(
               IOrderRepository orderRepository,
               IValidator<CreateOrderRequest> validator)
        {
            _orderRepository = orderRepository;
            _validator = validator;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var order = new Order
            {
                CustomerId = request.CustomerId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                Amount = request.Amount,

                OrderStatusId = 1,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = null
            };

            var createdOrder = await _orderRepository.CreateWithOutboxAsync(order);

            //await _orderPublisher.PublishAsync(createdOrder);

            return createdOrder;
        }
    }
}
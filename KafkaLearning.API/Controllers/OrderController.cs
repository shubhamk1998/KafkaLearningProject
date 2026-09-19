using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace KafkaLearning.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderPublisher _orderPublisher;

        public OrdersController(IOrderPublisher orderPublisher)
        {
            _orderPublisher = orderPublisher;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            await _orderPublisher.PublishAsync(order);

            return Ok(new
            {
                Message = "Order published successfully",
                Order = order
            });
        }
    }
}
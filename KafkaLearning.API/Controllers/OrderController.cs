using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace KafkaLearning.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            var createdOrder = await _orderService.CreateOrderAsync(order);

            return Ok(new
            {
                Message = "Order created and event published successfully",
                Order = createdOrder
            });
        }
    }
}
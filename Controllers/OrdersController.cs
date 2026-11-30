using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService service, ILogger<OrdersController> logger)
        {
            _orderService = service;
            _logger = logger;
        }

        /// <summary>
        /// GET api/Orders/{orderId}/delivery: returns the delivery status of an order
        /// </summary>
        /// <param name="orderId">The order ID to check</param>
        /// <returns>200 with the delivery status, or 404 if the order is not found</returns>
        [HttpGet("{orderId}/delivery")]
        public async Task<ActionResult<DeliveryStatusDTO>> GetDeliveryStatus(int orderId)
        {
            var deliveryStatusDTO = await _orderService.GetDeliveryStatusAsync(orderId);
            if (deliveryStatusDTO == null)
            {
                return NotFound($"Order {orderId} not found");
            }
            return Ok(deliveryStatusDTO);
        }
    }
}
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

        /// <summary> 
        /// GET api/Orders?customerId=90 : returns the customer's 5 newest orders. 
        /// </summary> 
        /// <param name="customerId">The customer ID to search for.</param> 
        /// <returns>200 with up to 5 orders, or 404 "No orders found." if there are none.</returns> 
        [HttpGet]
        public async Task<ActionResult<List<OrderSummaryDTO>>> GetOrdersByCustomer([FromQuery] int customerId)
        {
            var orders = await _orderService.GetRecentOrdersAsync(customerId);
            if (orders.Count == 0)
            {
                return NotFound("No orders found.");
            }
            return Ok(orders);
        }

        /// <summary>
        /// Gets an order and its line details.
        /// </summary>
        /// <param name="orderId">The ID of the order to retrieve.</param>
        /// <returns>200 with the order details, or 404 if the order is not found.</returns>
        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderDetailDTO>> GetOrderDetail(int orderId)
        {
            var orderDetailDTO =
                await _orderService.GetOrderDetailAsync(orderId);

            if (orderDetailDTO == null)
            {
                return NotFound($"Order {orderId} not found.");
            }

            return Ok(orderDetailDTO);
        }
    }
}
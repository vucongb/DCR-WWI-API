using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IOrderRepository repo, ILogger<OrderService> logger)
        {
            _orderRepo = repo;
            _logger = logger;
        }

        /// <summary>
        /// Gets the delivery status of an order: expected date, whether delivery is
        /// confirmed, and the confirmed delivery date
        /// </summary>
        /// <param name="orderId">The order ID to check</param>
        /// <returns>The delivery status, or null if the order does not exist</returns>
        public async Task<DeliveryStatusDTO?> GetDeliveryStatusAsync(int orderId)
        {
            try
            {
                var order = await _orderRepo.GetOrderWithInvoicesAsync(orderId);

                if (order == null) return null;

                var invoice = order.Invoices.FirstOrDefault();
                var deliveredTime = invoice?.ConfirmedDeliveryTime;
                var isDelivered = deliveredTime.HasValue;

                var deliveryStatus = new DeliveryStatusDTO
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    // ExpectedDeliveryDate is never null in WWI db,
                    // so "Expected delivery date unavailable" can't happen here
                    ExpectedDeliveryDate = order.ExpectedDeliveryDate.ToString("yyyy-MM-dd"),
                    IsDelivered = isDelivered,
                    DeliveredDate = deliveredTime,
                    DeliveryStatus = isDelivered ? "Delivered" : "Delivery not yet confirmed",
                };
                return deliveryStatus;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the delivery status.");
                throw;
            }
        }


        /// <summary> 
        /// Gets a customer's 5 newest orders as summaries (order ID + date). 
        /// </summary> 
        /// <param name="customerId">The customer ID to search for.</param> 
        /// <returns>Up to 5 order summaries. An empty list if there are none.</returns> 
        public async Task<List<OrderSummaryDTO>> GetRecentOrdersAsync(int customerId)
        {
            try
            {
                var orders = await _orderRepo.GetRecentOrdersByCustomerAsync(customerId);
                // Turn each Order (entity) into an OrderSummaryDTO
                return orders.Select(o => new OrderSummaryDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving orders for customer {CustomerId}.", customerId);
                throw;
            }
        }

        /// <summary>
        /// Gets the details for one order.
        /// </summary>
        /// <param name="orderId">The order ID to search for.</param>
        /// <returns>The order details, or null if the order does not exist.</returns>
        public async Task<OrderDetailDTO?> GetOrderDetailAsync(int orderId)
        {
            try
            {
                var order = await _orderRepo.GetOrderWithLinesAsync(orderId);

                if (order == null)
                    return null;

                return new OrderDetailDTO
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    // for each order in the list, make a new DTO like this.
                    Lines = order.OrderLines.Select(l => new OrderLineDTO
                    {
                        Description = l.Description,
                        Quantity = l.Quantity,
                    }).ToList(),
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while retrieving details for order {OrderId}.", orderId);
                throw;
            }
        }
    }
}

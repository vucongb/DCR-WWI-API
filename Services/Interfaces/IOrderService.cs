using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IOrderService
    {
        /// <summary>
        /// Gets the delivery status of an order: expected date, whether delivery is
        /// confirmed, and the confirmed delivery date
        /// </summary>
        /// <param name="orderId">The order ID to check</param>
        /// <returns>The delivery status, or null if the order does not exist</returns>
        Task<DeliveryStatusDTO?> GetDeliveryStatusAsync(int orderId);

        /// <summary> 
        /// Gets a customer's 5 newest orders as summaries (order ID + date). 
        /// </summary> 
        /// <param name="customerId">The customer ID to search for.</param> 
        /// <returns>Up to 5 order summaries. An empty list if there are none.</returns> 
        Task<List<OrderSummaryDTO>> GetRecentOrdersAsync(int customerId);

        /// <summary> 
        /// Gets the details for one order.
        /// </summary> 
        /// <param name="orderId">The order ID to search for.</param> 
        /// <returns>The order details, or null if the order does not exist</returns> 
        Task<OrderDetailDTO?> GetOrderDetailAsync(int orderId);
    }
}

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
    }
}

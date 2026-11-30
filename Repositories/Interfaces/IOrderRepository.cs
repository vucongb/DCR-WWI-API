using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        /// <summary>
        /// Gets one order with its invoices loaded (used for delivery status)
        /// </summary>
        /// <param name="orderId">The order ID to look up</param>
        /// <returns>The order with its invoices, or null if the order does not exist.</returns>
        Task<Order?> GetOrderWithInvoicesAsync(int orderId);
    }
}
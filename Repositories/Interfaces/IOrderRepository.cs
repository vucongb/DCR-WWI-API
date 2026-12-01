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

        /// <summary> 
        /// Gets the newest orders of one customer (newest first, max 5). 
        /// </summary> 
        /// <param name="customerId">The customer ID to search for.</param> 
        /// <returns> Up to 5 orders. An empty list if the customer has none.</returns> 
        Task<List<Order>> GetRecentOrdersByCustomerAsync(int customerId);

        /// <summary> 
        ///  Gets one order with its order lines loaded.
        /// </summary> 
        /// <param name="orderId">The orderID to search for</param> 
        /// <returns>The order with its lines, or null if the order does not exist</returns> 
        Task<Order?> GetOrderWithLinesAsync(int orderId);
    }
}
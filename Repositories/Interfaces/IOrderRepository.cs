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
        Task<List<Order>> GetRecentOrdersByCustomerAsync(int customerId);  // A list is never null, it's just empty when there's nothing. That's why you don't have <<?>>

        /// <summary> 
        ///  Gets one order with its order lines loaded.
        /// </summary> 
        /// <param name="orderId">The orderID to serch for</param> 
        /// <returns>The order line, or null if the order does not exsit</returns> 
        Task<Order?> GetOrderWithLinesAsync(int orderId); //One order might not exist → null. That's why you have <<?>>

    }
}
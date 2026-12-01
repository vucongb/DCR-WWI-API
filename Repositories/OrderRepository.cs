using WWI.WebAPI.Data;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace WWI.WebAPI.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(WideWorldContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Gets one order with its invoices loaded (used for delivery status)
        /// </summary>
        /// <param name="orderId">The order ID to look up</param>
        /// <returns>The order with its invoices, or null if the order does not exist.</returns>
        public async Task<Order?> GetOrderWithInvoicesAsync(int orderId)
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.Invoices)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the order with invoices.");
                throw;

            }
        }

        /// <summary> 
        /// Gets the newest orders of one customer (newest first, max 5). 
        /// </summary> 
        /// <param name="customerId"> The customer ID to search for. </param> 
        /// <returns>Up to 5 orders. An empty list if the customer has none.</returns> 
        public async Task<List<Order>> GetRecentOrdersByCustomerAsync(int customerId)
        {
            try
            {
                return await _context.Orders                      //wait for the database without freezing the server
                    .Where(o => o.CustomerId == customerId)     // only this customer  
                    .OrderByDescending(o => o.OrderDate)        // newest date first 
                    .ThenByDescending(o => o.OrderId)           // same date? newest ID first
                    .Take(5)                                    // max 5 
                    .ToListAsync();                             // run the query
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving orders for customer {CustomerId}.", customerId);
                throw;
            }
        }

        /// <summary> 
        ///  Gets one order with its order lines loaded.
        /// </summary> 
        /// <param name="orderId">The orderID to search for</param> 
        /// <returns>The order with its lines, or null if the order does not exist</returns> 
        public async Task<Order?> GetOrderWithLinesAsync(int orderId)
        {
            try
            {
                return await _context.Orders    //wait for the database without freezing the server
                    .Include(o => o.OrderLines) // Load the matching order's related order lines.
                    .FirstOrDefaultAsync(o => o.OrderId == orderId); // Find the order with this ID; return null if none is found.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving order {OrderId} with its lines.", orderId);
                throw;
            }
        }
    }
}

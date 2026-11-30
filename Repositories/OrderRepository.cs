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
    }
}

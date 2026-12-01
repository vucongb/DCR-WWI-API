namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// One order with its items: order ID, order date and the order lines
    /// </summary>
    public class OrderDetailDTO
    {
        public int OrderId { get; set; }

        // DateOnly: Order.OrderDate in the database is a date with no time
        public DateOnly OrderDate { get; set; }

        // Starts as an empty list so it is never null
        public List<OrderLineDTO> Lines { get; set; } = new List<OrderLineDTO>();

    }
}
namespace WWI.WebAPI.Data.DTOs
{
    /// <summary> 
    /// One order in a customer's order list: order number and order date. 
    /// </summary>
    public class OrderSummaryDTO
    {
        public int OrderId { get; set; }
        public DateOnly OrderDate { get; set; }
    }
}

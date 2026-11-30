namespace WWI.WebAPI.Data.DTOs
/// <summary> 
/// one order with its items/details (OrderId, OrderDate, OrderLine) 
/// </summary> public class OrderDetailDTO
{
    public class OrderDetailDTO
    {
        public int OrderId { get; set; }
        public DateOnly OrderDate { get; set; } //DateOnly : the database Order.OrderDate is a date with no time, our team use th same type
        public List<OrderLineDTO> Lines { get; set; } = new List<OrderLineDTO>(); // gives a starting value so it's never null  + A DTO can contain other DTOs.

    }
}

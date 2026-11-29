namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// Represents the delivery status of an order, 
    /// including relevant details such as 
    /// order ID, order date, expected delivery date, delivery status, and delivered date.
    /// </summary>
    public class DeliveryStatusDTO
    {
        public int OrderId { get; set; }

        public DateOnly OrderDate { get; set; }

        public string ExpectedDeliveryDate { get; set; } = string.Empty;

        public bool IsDelivered { get; set; }

        public string DeliveryStatus { get; set; } = string.Empty;

        public DateTime? DeliveredDate { get; set; }
    }
}
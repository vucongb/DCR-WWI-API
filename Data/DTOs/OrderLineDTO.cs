namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// One item in an order: what was ordered and how many
    /// </summary>
    public class OrderLineDTO
    {
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
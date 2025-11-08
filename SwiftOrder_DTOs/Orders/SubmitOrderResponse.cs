namespace SwiftOrder.DTOs.Orders
{
    public class SubmitOrderResponse
    {
        public Guid OrderId { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; } = "Pending";
    }
}

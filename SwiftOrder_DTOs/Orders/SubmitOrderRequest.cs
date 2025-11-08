namespace SwiftOrder.DTOs.Orders
{
    public class SubmitOrderRequest
    {
        public Guid CustomerId { get; set; }
        public Guid RestaurantId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new();
        public bool? DeliveryService { get; set; }
        public string? PaymentMethod { get; set; }
        public decimal Tip { get; set; }
    }

    public class OrderItemDto
    {
        public Guid MenuItemId { get; set; }
        public int Quantity { get; set; }
        public string? SpecialInstructions { get; set; }
    }
}


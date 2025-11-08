namespace SwiftOrder.Model;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public List<OrderItem>? OrderItems { get; set; } = new();
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public bool? DeliveryService { get; set; }
    public int OrderNumber { get; set; }
    public bool? IsPaid { get; set; }
    public string? PaymentMethod { get; set; }
    public Tips? Tip { get; set; }
}

public enum OrderStatus
{
    Pending,
    Preparing,
    Ready,
    Delivered,
    Cancelled
}


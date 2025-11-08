namespace SwiftOrder.Model;

public class Customer: User
{
    public Guid CustomerId { get; set; } = Guid.NewGuid();
    public List<Restaurant>? FavoriteRestaurants { get; set; }
    public List<Order>? OrderHistory { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? PaymentInfo { get; set; }
    public bool IsActive { get; set; }
    
}
namespace SwiftOrder.Model;
public class MenuCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public Guid RestaurantId { get; set; }
}
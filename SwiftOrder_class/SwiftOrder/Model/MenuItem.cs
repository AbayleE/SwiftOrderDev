namespace SwiftOrder.Model;

public class MenuItem
{
    public Guid MenutItemId { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public MenuCategory? Category { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid? CustomerId { get; set; }

}
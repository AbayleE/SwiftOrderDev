namespace SwiftOrder.Model;

public class Restaurant
{
    public Guid RestaurantId { get; set; } = Guid.NewGuid();    
    public Guid? OwnerUserId { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public List<MenuCategory>? MenuCategories { get; set; }
    public List<MenuItem>? MenuItems { get; set; }
    public List<Order>? Orders { get; set; }
    public List<Employees>? Employees { get; set; }
    public List<Customer>? Customers { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsOpen { get; set; }
    public string? OpeningHours { get; set; }
    public decimal Rating { get; set; }

}

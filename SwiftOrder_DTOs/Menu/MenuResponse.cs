namespace SwiftOrder_DTOs.Menu
{
    public class MenuResponse
    {
        public Guid RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public List<MenuCategoryDto> Categories { get; set; } = new();
    }

    public class MenuCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public List<MenuItemDto> Items { get; set; } = new();
    }

    public class MenuItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
    }
}

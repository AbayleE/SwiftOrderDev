using Microsoft.EntityFrameworkCore;
using SwiftOrder;

namespace SwiftOrder_Data
{
    public class SwiftOrderDbContext : DbContext
    {
        public SwiftOrderDbContext(DbContextOptions<SwiftOrderDbContext> options) : base(options) {}

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<Tips> Tips { get; set; }
        public DbSet<Reciept> Reciepts { get; set; }
    }
}

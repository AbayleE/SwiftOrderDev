public interface ICustomerService
{
    Task RegisterCustomerAsync(Customer customer);
    Task<Customer?> GetCustomerByIdAsync(Guid customerId);
    Task AddFavoriteRestaurantAsync(Guid customerId, Guid restaurantId);
    Task<List<Restaurant>> GetFavoriteRestaurantsAsync(Guid customerId);
}

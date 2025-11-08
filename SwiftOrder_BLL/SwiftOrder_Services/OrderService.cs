using SwiftOrderBLL.Interfaces;
using SwiftOrder.DTOs.Orders;

namespace SwiftOrderBLL.Services
{
    public class OrderService : IOrderService
    {
        public async Task<Guid> SubmitOrderAsync(SubmitOrderRequest request)
        {
            var newOrder = new Order();
            newOrder.orderId = Guid.NewGuid(); 


            return orderId;
        }
    }
}

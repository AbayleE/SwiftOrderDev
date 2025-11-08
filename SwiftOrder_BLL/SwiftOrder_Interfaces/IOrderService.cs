using SwiftOrder.DTOs.Orders

namespace SwiftOrderBLL.Interfaces
{
    public interface IOrderService
    {
        Task<Guid> SubmitOrderAsync(SubmitOrderRequest request);
    }
}

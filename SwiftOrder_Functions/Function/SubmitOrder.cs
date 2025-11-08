using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
//using SwiftOrder.Model;
using SwiftOrder_DTOs.Orders;


namespace SwifOrder.Function;

public class SubmitOrder(IOrderService OrderService)
{
    [Function("submitOrder")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post" , Route = "/order")] HttpRequest req)
    {
        string requestBody = new StreamReader(req.Body).ReadToEndAsync() ?? throw new ArgumentNullException(nameof(requestObj), "Submit Order Request is Null");
        var requestObj = JsonConvert.DeserializeObject<SubmitOrderRequest>(requestBody);
       
        var orderId = OrderService.SubmitOrderAsync();
        
        return new OkObjectResult(new { OrderId = orderId });
    }
}
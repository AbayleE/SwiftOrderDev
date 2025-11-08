namespace SwiftOrder.Model;
public class Reciept
{
    public Guid RecieptId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public decimal Tip { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.Now;
}
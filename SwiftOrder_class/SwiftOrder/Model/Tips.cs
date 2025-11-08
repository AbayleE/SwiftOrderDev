namespace SwiftOrder.Model;

public class Tips
{
    public int Id { get; set; }
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
}
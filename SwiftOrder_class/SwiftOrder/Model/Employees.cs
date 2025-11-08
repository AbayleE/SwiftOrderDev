namespace  SwiftOrder.Model;

public class Employees : User
{
    public Guid EmployeeId { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public EmployeeRole EmployeeRole { get; set; }
    public bool IsActive { get; set; }

}

public enum EmployeeRole
{
    Admin,
    Manager,
    Staff
}
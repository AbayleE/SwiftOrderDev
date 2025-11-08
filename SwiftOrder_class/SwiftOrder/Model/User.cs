namespace SwiftOrder.Model;

//Base User class
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
    public Role? Role { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? FullName { get; set; }

}

public enum Role
{
    Customer,
    Employee,
    Admin
}

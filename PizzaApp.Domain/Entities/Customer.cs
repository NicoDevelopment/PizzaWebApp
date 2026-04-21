namespace PizzaApp.Domain.Entities;
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public string Address { get; set; } = "";
}
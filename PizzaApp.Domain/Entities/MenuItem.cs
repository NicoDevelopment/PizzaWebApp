namespace PizzaApp.Domain.Entities;

public class MenuItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required string Description { get; set; }
    public required string ImageUrl { get; set; }
    public required string Category { get; set; }
}


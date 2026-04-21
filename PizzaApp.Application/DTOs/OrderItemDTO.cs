
namespace PizzaApp.Application.DTOs;
public class OrderItemDTO
{
    public int Id { get; set; }

    public int MenuItemId { get; set; }

    public string MenuItemName { get; set; } = "";

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
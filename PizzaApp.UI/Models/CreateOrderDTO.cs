using System.ComponentModel.DataAnnotations;

namespace PizzaApp.UI.Models;

public class CreateOrderDTO
{
    public int CustomerId { get; set; }
    public List<OrderItemDTO> OrderItems { get; set; } = [];
    
    [Required(ErrorMessage = "Delivering address is required")]
    public string DeliveringAddress { get; set; } = "";
}
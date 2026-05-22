
using PizzaApp.Domain.Enums;

namespace PizzaApp.Application.DTOs;

public class OrderDTO
{
    public int Id { get; set; }
    public DateTime OrderDateTime { get; set; }
    public decimal TotalAmount { get; set; }
    public CustomerDTO? Customer { get; set; }
    public string DeliveringAddress { get; set; } = "";
    public List<OrderItemDTO> OrderItems { get; set; } = [];

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}
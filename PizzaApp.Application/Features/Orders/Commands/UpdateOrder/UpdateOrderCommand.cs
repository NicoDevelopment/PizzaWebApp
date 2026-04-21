using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Orders.Commands.UpdateOrder;
public class UpdateOrderCommand: IRequest<OrderDTO>
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string DeliveringAddress { get; set; }= "";
    public List<OrderItemDTO> OrderItems { get; set; } = [];
    
}
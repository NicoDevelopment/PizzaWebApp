using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.OrderItems.Commands.UpdateOrderItem;
public class UpdateOrderItemCommand: IRequest<OrderItemDTO>
{
    public int Id { get; set; }
    public int PizzaId { get; set; }
    public int Quantity { get; set; }
    
}
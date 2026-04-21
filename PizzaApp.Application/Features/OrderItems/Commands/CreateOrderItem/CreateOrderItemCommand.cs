using MediatR;

namespace PizzaApp.Application.Features.OrderItems.Commands.CreateOrderItem;
public class CreateOrderItemCommand : IRequest<int>
{
    public int PizzaId { get; set; }
    public int Quantity { get; set; }
}
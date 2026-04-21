using MediatR;

namespace PizzaApp.Application.Features.Orders.Commands.DeleteOrder;
public class DeleteOrderCommand:IRequest<bool>
{
    public int Id { get; set; }
}
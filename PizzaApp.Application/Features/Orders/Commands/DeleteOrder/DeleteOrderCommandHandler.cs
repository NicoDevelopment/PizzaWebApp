using MediatR;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.Orders.Commands.DeleteOrder;
public class DeleteOrderHandler(IOrderRepository orderRepository) : IRequestHandler<DeleteOrderCommand, bool>
{
    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        return await orderRepository.DeleteOrderAsync(request.Id);
    }   
}
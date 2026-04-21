using MediatR;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.OrderItems.Commands.DeleteOrderItem;
public class DeleteOrderItemHandler(IOrderItemRepository orderItemRepository) : IRequestHandler<DeleteOrderItemCommand, bool>
{
    public async Task<bool> Handle(DeleteOrderItemCommand request, CancellationToken cancellationToken)
    {
        return await orderItemRepository.DeleteOrderItemAsync(request.Id);
    }
}
using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.OrderItems.Commands.UpdateOrderItem;
public class UpdateOrderItemCommandHandler(IOrderItemRepository orderItemRepository, IMapper mapper):IRequestHandler<UpdateOrderItemCommand, OrderItemDTO>
{
    public async Task<OrderItemDTO> Handle(UpdateOrderItemCommand command,CancellationToken cancellationToken)
    {
        var orderItem = await orderItemRepository.GetOrderItemByIdAsync(command.Id);

        mapper.Map(command, orderItem);
        
        await orderItemRepository.UpdateOrderItemAsync(orderItem);

        return mapper.Map<OrderItemDTO>(orderItem);
    }

}
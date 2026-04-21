using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.Orders.Commands.UpdateOrder;
public class UpdateOrderCommandHandler(IOrderRepository orderRepository, IMapper mapper):IRequestHandler<UpdateOrderCommand, OrderDTO>
{
    public async Task<OrderDTO> Handle(UpdateOrderCommand command,CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderByIdAsync(command.Id);
        order!.UpdatedOrderDateTime = DateTime.UtcNow;

        mapper.Map(command, order);
        
        await orderRepository.UpdateOrderAsync(order);

        return mapper.Map<OrderDTO>(order);
    }

}
using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.OrderItems.Queries.GetOrderItem;
using PizzaApp.Application.Interfaces;

public class GetOrderItemHandler(IOrderItemRepository orderItemRepository, IMapper mapper) : IRequestHandler<GetOrderItemQuery, OrderItemDTO>
{
    public async Task<OrderItemDTO> Handle(GetOrderItemQuery request, CancellationToken cancellationToken)
    {
        var orderItem = await orderItemRepository.GetOrderItemByIdAsync(request.Id);
        return mapper.Map<OrderItemDTO>(orderItem);
    }
}

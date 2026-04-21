using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.Orders.Queries.GetOrder;
public class GetOrderHandler(IOrderRepository orderRepository, IMapper mapper) : IRequestHandler<GetOrderQuery, OrderDTO>
{
    public async Task<OrderDTO> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderByIdAsync(request.Id);
        return mapper.Map<OrderDTO>(order);
    }
}

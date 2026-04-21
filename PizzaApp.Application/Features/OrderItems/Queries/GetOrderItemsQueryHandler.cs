using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.OrderItems.Queries.GetOrderItems;
using PizzaApp.Application.Interfaces;

public class GetOrderItemsHandler(IDatabaseContext databaseContext, IMapper mapper) : IRequestHandler<GetOrderItemsQuery, List<OrderItemDTO>>
{
    public async Task<List<OrderItemDTO>> Handle(GetOrderItemsQuery request, CancellationToken cancellationToken)
    {
        return await databaseContext.OrderItems.ProjectTo<OrderItemDTO>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
    }
}
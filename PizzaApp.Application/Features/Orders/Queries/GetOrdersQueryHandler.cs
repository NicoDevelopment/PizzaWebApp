using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.Orders.Queries.GetOrders;

public class GetOrdersHandler(IDatabaseContext databaseContext, IMapper mapper) : IRequestHandler<GetOrdersQuery, List<OrderDTO>>
{
    public async Task<List<OrderDTO>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = databaseContext.Orders.AsQueryable();
        if (request.CustomerId != 0)
        {
            query = query.Where(order => order.CustomerId == request.CustomerId);
        }
        return await query.ProjectTo<OrderDTO>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
    }
}
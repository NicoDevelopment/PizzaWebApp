using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.Customers.Queries.GetCustomers;
public class GetCustomersHandler(IDatabaseContext databaseContext, IMapper mapper) : IRequestHandler<GetCustomersQuery, List<CustomerDTO>>
{
    public async Task<List<CustomerDTO>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        return await databaseContext.Customers.ProjectTo<CustomerDTO>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
    }
}
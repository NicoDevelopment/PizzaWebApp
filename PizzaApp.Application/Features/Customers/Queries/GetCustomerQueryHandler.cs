using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Customers.Queries.GetCustomer;
public class GetCustomerHandler(ICustomerRepository customerRepository, IMapper mapper) : IRequestHandler<GetCustomerQuery, CustomerDTO>
{
    public async Task<CustomerDTO> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetCustomerByIdAsync(request.Id);
        return mapper.Map<CustomerDTO>(customer);
    }
}
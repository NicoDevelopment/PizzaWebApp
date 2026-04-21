using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Customers.Queries.GetCustomers;
public class GetCustomersQuery:IRequest<List<CustomerDTO>>
{
    
}
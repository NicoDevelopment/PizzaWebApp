using MediatR;
using PizzaApp.Application.DTOs;
namespace PizzaApp.Application.Features.Customers.Queries.GetCustomer;
public class GetCustomerQuery:IRequest<CustomerDTO>
{
    public int Id { get; set; }
}
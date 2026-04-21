using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Customers.Commands.UpdateCustomer;
public class UpdateCustomerCommand : IRequest<CustomerDTO>
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Address { get; set; }
}
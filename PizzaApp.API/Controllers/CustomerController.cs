using MediatR;
using Microsoft.AspNetCore.Mvc;
using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.Customers.Commands.DeleteCustomer;
using PizzaApp.Application.Features.Customers.Commands.UpdateCustomer;
using PizzaApp.Application.Features.Customers.Queries.GetCustomer;
using PizzaApp.Application.Features.Customers.Queries.GetCustomers;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CustomerController(IMediator mediator) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var customers = await mediator.Send(new GetCustomersQuery());
        return Ok(ApiResponse<List<CustomerDTO>>.Ok(customers));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var customer = await mediator.Send(new GetCustomerQuery { Id = id });
        if (customer is null)
        {
            return NotFound(ApiResponse<string>.Fail("Customer not found"));
        }
        return Ok(ApiResponse<CustomerDTO>.Ok(customer));
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerCommand command)
    {
        command.Id = id;
        var customer = await mediator.Send(command);
        if (customer is null)
        {
            return NotFound(ApiResponse<string>.Fail("Customer not found"));
        }
        return Ok(ApiResponse<CustomerDTO>.Ok(customer));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await mediator.Send(new DeleteCustomerCommand { Id = id });
        if (!isDeleted)
        {
            return NotFound(ApiResponse<string>.Fail($"No Customer with ID {id} found to delete"));
        }
        return Ok(ApiResponse<bool>.Ok(true));
    }
}
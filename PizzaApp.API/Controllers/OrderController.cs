using MediatR;
using Microsoft.AspNetCore.Mvc;
using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.Orders.Commands.CreateOrder;
using PizzaApp.Application.Features.Orders.Commands.DeleteOrder;
using PizzaApp.Application.Features.Orders.Commands.UpdateOrder;
using PizzaApp.Application.Features.Orders.Queries.GetOrder;
using PizzaApp.Application.Features.Orders.Queries.GetOrders;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrderController(IMediator mediator) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var orders = await mediator.Send(new GetOrdersQuery());
        return Ok(ApiResponse<List<OrderDTO>>.Ok(orders));
    }

    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomer(int customerId)
    {
        var orders = await mediator.Send(new GetOrdersQuery { CustomerId = customerId });
        return Ok(ApiResponse<List<OrderDTO>>.Ok(orders));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var order = await mediator.Send(new GetOrderQuery { Id = id });
        if (order is null)
        {
            return NotFound(ApiResponse<string>.Fail("Order not found"));
        }
        return Ok(ApiResponse<OrderDTO>.Ok(order));
    }


    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderCommand command)
    {
        var orderId = await mediator.Send(command);
        return Created($"/api/v1/orders/{orderId}", ApiResponse<int>.Ok(orderId));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateOrderCommand command)
    {
        command.Id = id;
        var order = await mediator.Send(command);
        if (order is null)
        {
            return NotFound(ApiResponse<string>.Fail("Order not found"));
        }
        return Ok(ApiResponse<OrderDTO>.Ok(order));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await mediator.Send(new DeleteOrderCommand { Id = id });
        if (!isDeleted)
        {
            return NotFound(ApiResponse<string>.Fail($"No Order with ID {id} found to delete"));
        }
        return Ok(ApiResponse<bool>.Ok(true));
    }
}
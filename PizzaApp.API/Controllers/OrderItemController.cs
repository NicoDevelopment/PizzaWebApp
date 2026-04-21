using MediatR;
using Microsoft.AspNetCore.Mvc;
using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.OrderItems.Commands.DeleteOrderItem;
using PizzaApp.Application.Features.OrderItems.Commands.UpdateOrderItem;
using PizzaApp.Application.Features.OrderItems.Queries.GetOrderItem;
using PizzaApp.Application.Features.OrderItems.Queries.GetOrderItems;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrderItemController(IMediator mediator) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var orderItems = await mediator.Send(new GetOrderItemsQuery());
        return Ok(ApiResponse<List<OrderItemDTO>>.Ok(orderItems));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var orderItem = await mediator.Send(new GetOrderItemQuery { Id = id });
        if (orderItem is null)
        {
            return NotFound(ApiResponse<string>.Fail("Order item not found"));
        }
        return Ok(ApiResponse<OrderItemDTO>.Ok(orderItem));
    }

    // [HttpPost]
    // public async Task<IActionResult> Create(CreateOrderItemCommand command)
    // {
    //     var orderItemId = await mediator.Send(command);
    //     return Created($"/api/v1/orderItems/{orderItemId}", ApiResponse<int>.Ok(orderItemId));
    // }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateOrderItemCommand command)
    {
        command.Id = id;
        var orderItem = await mediator.Send(command);
        if (orderItem is null)
        {
            return NotFound(ApiResponse<string>.Fail("Order item not found"));
        }
        return Ok(ApiResponse<OrderItemDTO>.Ok(orderItem));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await mediator.Send(new DeleteOrderItemCommand { Id = id });
        if (!isDeleted)
        {
            return NotFound(ApiResponse<string>.Fail($"No Order Item with ID {id} found to delete"));
        }
        return Ok(ApiResponse<bool>.Ok(true));
    }
}
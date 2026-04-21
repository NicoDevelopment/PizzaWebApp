using MediatR;
using Microsoft.AspNetCore.Mvc;
using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.MenuItems.Commands.CreateMenuItem;
using PizzaApp.Application.Features.MenuItems.Commands.DeleteMenuItem;
using PizzaApp.Application.Features.Pizzas.Commands.UpdateMenuItem;
using PizzaApp.Application.Features.Pizzas.Queries.GetMenuItems;


[ApiController]
[Route("api/v1/[controller]")]
public class MenuItemController(IMediator mediator) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var menuItems = await mediator.Send(new GetMenuItemsQuery());
        return Ok(ApiResponse<List<MenuItemDTO>>.Ok(menuItems));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var menuItem = await mediator.Send(new GetMenuItemQuery { Id = id });
        if (menuItem is null)
        {
            return NotFound(ApiResponse<string>.Fail("Menu item not found"));
        }
        return Ok(ApiResponse<MenuItemDTO>.Ok(menuItem));
    }

    [HttpGet("category/{category}")]
    public async Task<IActionResult> Get(string category)
    {
        var menuItems = await mediator.Send(new GetMenuItemsQuery { Category = category });
        return Ok(ApiResponse<List<MenuItemDTO>>.Ok(menuItems));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMenuItemCommand command)
    {
        var menuItemId = await mediator.Send(command);
        return Created($"/api/v1/menuitems/{menuItemId}", ApiResponse<int>.Ok(menuItemId));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateMenuItemCommand command)
    {
        command.Id = id;
        var menuItem = await mediator.Send(command);
        if (menuItem is null)
        {
            return NotFound(ApiResponse<string>.Fail("Menu item not found"));
        }
        return Ok(ApiResponse<MenuItemDTO>.Ok(menuItem));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await mediator.Send(new DeleteMenuItemCommand { Id = id });
        if (!isDeleted)
        {
            return NotFound(ApiResponse<string>.Fail($"No Menu item with ID {id} found to delete"));
        }
        return Ok(ApiResponse<bool>.Ok(true));
    }
}
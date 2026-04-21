using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Pizzas.Queries.GetMenuItems;
public class GetMenuItemsQuery:IRequest<List<MenuItemDTO>>
{
    public string Category { get; set; } = null!;
    
}
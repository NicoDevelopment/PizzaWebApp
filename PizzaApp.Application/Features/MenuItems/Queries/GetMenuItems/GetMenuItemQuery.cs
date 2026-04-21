using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Pizzas.Queries.GetMenuItems;
public class GetMenuItemQuery:IRequest<MenuItemDTO>
{
    public int Id { get; set; }
    public string Category { get; set; } = null!;
}
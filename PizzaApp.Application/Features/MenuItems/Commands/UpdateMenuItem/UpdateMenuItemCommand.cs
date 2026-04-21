using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Pizzas.Commands.UpdateMenuItem;
public class UpdateMenuItemCommand: IRequest<MenuItemDTO>
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required string Description { get; set; }
    public required string ImageUrl { get; set; }

}
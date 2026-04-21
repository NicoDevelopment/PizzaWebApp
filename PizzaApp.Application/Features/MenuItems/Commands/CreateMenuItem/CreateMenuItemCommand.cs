using MediatR;

namespace PizzaApp.Application.Features.MenuItems.Commands.CreateMenuItem;
public class CreateMenuItemCommand: IRequest<int>
{
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required string Description { get; set; }
    public required string ImageUrl { get; set; }
    public required string Category { get; set; }



}
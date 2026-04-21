using AutoMapper;
using MediatR;
using PizzaApp.Application.Features.MenuItems.Commands.CreateMenuItem;
using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Features.MenuItems.Commands.CreateMenuItem;
public class CreateMenuItemCommandHandler(IMenuItemRepository menuItemRepository, IMapper mapper):IRequestHandler<CreateMenuItemCommand, int>
{
    public async Task<int> Handle(CreateMenuItemCommand command,CancellationToken cancellationToken)
    {
        var menuItem = mapper.Map<MenuItem>(command);

        await menuItemRepository.AddMenuItemAsync(menuItem);
        return menuItem.Id;
    }

}
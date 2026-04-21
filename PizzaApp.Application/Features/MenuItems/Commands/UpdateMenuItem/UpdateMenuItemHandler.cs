using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.Pizzas.Commands.UpdateMenuItem;
using PizzaApp.Application.Interfaces;

public class UpdateMenuItemCommandHandler(IMenuItemRepository menuItemRepository, IMapper mapper):IRequestHandler<UpdateMenuItemCommand, MenuItemDTO>
{
    public async Task<MenuItemDTO> Handle(UpdateMenuItemCommand command,CancellationToken cancellationToken)
    {
        var menuItem = await menuItemRepository.GetMenuItemByIdAsync(command.Id);

        // if (menuItem is null)
        // {
        //     throw new InvalidOperationException("menuItem not foundd");
        // }

        mapper.Map(command, menuItem);
        
        await menuItemRepository.UpdateMenuItemAsync(menuItem);

        return mapper.Map<MenuItemDTO>(menuItem);
    }

}
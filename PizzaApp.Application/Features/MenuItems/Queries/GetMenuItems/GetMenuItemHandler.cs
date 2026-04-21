using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.Pizzas.Queries.GetMenuItems;
public class GetMenuItemHandler(IMenuItemRepository menuItemRepository, IMapper mapper) : IRequestHandler<GetMenuItemQuery, MenuItemDTO>
{
    public async Task<MenuItemDTO> Handle(GetMenuItemQuery request, CancellationToken cancellationToken)
    {
        var pizza = await menuItemRepository.GetMenuItemByIdAsync(request.Id);
        return mapper.Map<MenuItemDTO>(pizza);
    }
}
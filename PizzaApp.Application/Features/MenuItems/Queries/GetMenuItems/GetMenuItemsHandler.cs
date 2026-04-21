using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.Pizzas.Queries.GetMenuItems;
using PizzaApp.Application.Interfaces;

namespace PizzaApp.Application.Features.MenuItems.Queries.GetMenuItems;

public class GetMenuItemsHandler(IDatabaseContext databaseContext, IMapper mapper) : IRequestHandler<GetMenuItemsQuery, List<MenuItemDTO>>
{
    public async Task<List<MenuItemDTO>> Handle(GetMenuItemsQuery request, CancellationToken cancellationToken)
    {
        var query = databaseContext.MenuItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var category = request.Category.Trim().ToLower();
            query = query.Where(x => x.Category.ToLower() == category);
        }

        return await query
            .ProjectTo<MenuItemDTO>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

}
using AutoMapper;
using MediatR;
using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Features.OrderItems.Commands.CreateOrderItem;
public class CreateOrderItemCommandHandler(IOrderItemRepository orderItemRepository, IMenuItemRepository menuItemRepository, IMapper mapper):IRequestHandler<CreateOrderItemCommand, int>
{
    public async Task<int> Handle(CreateOrderItemCommand command,CancellationToken cancellationToken)
    {
        var orderItem = mapper.Map<OrderItem>(command);

        var menuItem = await menuItemRepository.GetMenuItemByIdAsync(command.PizzaId) ?? throw new InvalidOperationException("Menu item not found");
        orderItem.MenuItem = menuItem;
        orderItem.UnitPrice = menuItem.Price;

        await orderItemRepository.AddOrderItemAsync(orderItem);
        return orderItem.Id;
    }

}
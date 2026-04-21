
using MediatR;
using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler(IOrderRepository orderRepository, IMenuItemRepository menuItemRepository, ICustomerRepository customerRepository) : IRequestHandler<CreateOrderCommand, int>
{

    public async Task<int> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            CustomerId = command.CustomerId,
            OrderDateTime = DateTime.UtcNow,
            UpdatedOrderDateTime = DateTime.UtcNow,
            DeliveringAddress = command.DeliveringAddress,
            OrderItems = []
        };

        await AssignCustomer(command, order);

        await CreateOrderItems(command, order);

        order.TotalAmount = order.OrderItems
            .Sum(item => item.UnitPrice * item.Quantity);

        await orderRepository.AddOrderAsync(order);

        return order.Id;
    }

    private async Task CreateOrderItems(CreateOrderCommand command, Order order)
    {
        foreach (var item in command.OrderItems)
        {
            var menuItem = await menuItemRepository.GetMenuItemByIdAsync(item.MenuItemId) ?? throw new Exception($"Menu item with id {item.MenuItemId} not found");

            var orderItem = new OrderItem
            {
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Quantity = item.Quantity,
                UnitPrice = menuItem.Price,
                Order = order
            };

            order.OrderItems.Add(orderItem);
        }
    }

    private async Task AssignCustomer(CreateOrderCommand command, Order order)
    {
        if (command.CustomerId != 0)
        {
            var customer = await customerRepository.GetCustomerByIdAsync(command.CustomerId) ?? throw new Exception("Customer not found");
            order.CustomerId = customer.Id;
        }
        else
        {
            order.Customer = new Customer
            {
                Name = "Guest",
                Email = "",
                Address = command.DeliveringAddress,
                PasswordHash = ""
            };
        }
    }
}
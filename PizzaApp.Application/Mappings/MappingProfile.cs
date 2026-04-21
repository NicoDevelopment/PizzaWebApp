using AutoMapper;
using PizzaApp.Application.DTOs;
using PizzaApp.Application.Features.Customers.Commands.UpdateCustomer;
using PizzaApp.Application.Features.MenuItems.Commands.CreateMenuItem;
using PizzaApp.Application.Features.OrderItems.Commands.CreateOrderItem;
using PizzaApp.Application.Features.OrderItems.Commands.UpdateOrderItem;
using PizzaApp.Application.Features.Orders.Commands.CreateOrder;
using PizzaApp.Application.Features.Orders.Commands.UpdateOrder;
using PizzaApp.Application.Features.Pizzas.Commands.UpdateMenuItem;
using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Mappings;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<MenuItem, MenuItemDTO>();
        CreateMap<CreateMenuItemCommand, MenuItem>();
        CreateMap<UpdateMenuItemCommand, MenuItem>();
        CreateMap<Order, OrderDTO>();
        CreateMap<CreateOrderCommand, Order>();
        CreateMap<UpdateOrderCommand, Order>();
        CreateMap<Customer, CustomerDTO>();
        CreateMap<UpdateCustomerCommand, Customer>();
        CreateMap<OrderItem, OrderItemDTO>();
        CreateMap<CreateOrderItemCommand, OrderItem>();
        CreateMap<UpdateOrderItemCommand, OrderItem>();
    }
}
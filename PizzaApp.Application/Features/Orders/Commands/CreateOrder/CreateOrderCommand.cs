
using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Orders.Commands.CreateOrder;
public class CreateOrderCommand: IRequest<int>
{
    public int CustomerId { get; set; }
    public List<OrderItemDTO> OrderItems { get; set; } = [];

    public string DeliveringAddress { get; set; } = "";
}
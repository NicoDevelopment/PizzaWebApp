using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Orders.Queries.GetOrders;

public class GetOrdersQuery : IRequest<List<OrderDTO>>
{
    public int CustomerId { get; set; }
}
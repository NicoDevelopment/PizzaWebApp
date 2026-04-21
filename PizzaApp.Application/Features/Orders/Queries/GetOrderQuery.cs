using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Orders.Queries.GetOrder;
public class GetOrderQuery:IRequest<OrderDTO>
{
    public int Id { get; set; }
}
using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.OrderItems.Queries.GetOrderItem;
public class GetOrderItemQuery:IRequest<OrderItemDTO>
{
    public int Id { get; set; }
}
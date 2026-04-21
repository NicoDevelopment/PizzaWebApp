using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.OrderItems.Queries.GetOrderItems;   
public class GetOrderItemsQuery:IRequest<List<OrderItemDTO>>
{
    
}
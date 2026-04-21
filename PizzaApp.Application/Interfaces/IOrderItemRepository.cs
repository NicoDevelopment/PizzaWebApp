using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Interfaces;
public interface IOrderItemRepository
{
    Task AddOrderItemAsync(OrderItem orderItem);
    Task<OrderItem?> GetOrderItemByIdAsync(int id);
    Task UpdateOrderItemAsync(OrderItem orderItem);
    Task<bool> DeleteOrderItemAsync(int id);
}
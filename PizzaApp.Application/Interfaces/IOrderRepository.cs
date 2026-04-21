using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Interfaces;
public interface IOrderRepository
{
    Task AddOrderAsync(Order order);
    Task<Order?> GetOrderByIdAsync(int id);
    Task UpdateOrderAsync(Order order);
    Task<bool> DeleteOrderAsync(int id);
}
using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Entities;
using PizzaApp.Infrastructure.Persistence;

namespace PizzaApp.Infrastructure.Repositories;

public class OrderItemRepository(DatabaseContext dbContext) : IOrderItemRepository
{
    public async Task AddOrderItemAsync(OrderItem orderItem)
    {
        dbContext.OrderItems.Add(orderItem);
        await dbContext.SaveChangesAsync();
    }

    public async Task<OrderItem?> GetOrderItemByIdAsync(int id)
    {
        return await dbContext.OrderItems.FindAsync(id);
    }

    public async Task UpdateOrderItemAsync(OrderItem orderItem)
    {
        dbContext.OrderItems.Update(orderItem);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteOrderItemAsync(int id)
    {
        var orderItem = await dbContext.OrderItems.FindAsync(id);
        if (orderItem != null)
        {
            dbContext.OrderItems.Remove(orderItem);
            await dbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
using Microsoft.EntityFrameworkCore;
using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Entities;
using PizzaApp.Infrastructure.Persistence;

namespace PizzaApp.Infrastructure.Repositories;

public class OrderRepository(DatabaseContext dbContext) : IOrderRepository
{
    public async Task AddOrderAsync(Order order)
    {
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await dbContext.Orders.Include(order => order.OrderItems).ThenInclude(orderItem => orderItem.MenuItem).Include(order => order.Customer).FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task UpdateOrderAsync(Order order)
    {
        dbContext.Orders.Update(order);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        var order = await dbContext.Orders.FindAsync(id);
        if (order != null)
        {
            dbContext.Orders.Remove(order);
            await dbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
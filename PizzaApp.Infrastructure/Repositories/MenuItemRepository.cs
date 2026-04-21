using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Entities;
using PizzaApp.Infrastructure.Persistence;

namespace PizzaApp.Infrastructure.Repositories;

public class MenuItemRepository(DatabaseContext dbContext) : IMenuItemRepository
{
    public async Task AddMenuItemAsync(MenuItem menuItem)
    {
        dbContext.MenuItems.Add(menuItem);
        await dbContext.SaveChangesAsync();
    }

    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        return await dbContext.MenuItems.FindAsync(id);
    }

    public async Task UpdateMenuItemAsync(MenuItem menuItem)
    {
        dbContext.MenuItems.Update(menuItem);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteMenuItemAsync(int id)
    {
        var menuItem = await dbContext.MenuItems.FindAsync(id);
        if (menuItem != null)
        {
            dbContext.MenuItems.Remove(menuItem);
            await dbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
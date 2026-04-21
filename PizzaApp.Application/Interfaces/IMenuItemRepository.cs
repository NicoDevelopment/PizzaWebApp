using PizzaApp.Domain.Entities;

namespace PizzaApp.Application.Interfaces;

public interface IMenuItemRepository
{
    Task AddMenuItemAsync(MenuItem menuItem);
    Task<MenuItem?> GetMenuItemByIdAsync(int id);
    Task UpdateMenuItemAsync(MenuItem menuItem);
    Task<bool> DeleteMenuItemAsync(int id);
}
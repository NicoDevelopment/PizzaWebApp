using PizzaApp.Application.DTOs;

namespace PizzaApp.UI.Services;

public class CartService
{
    public readonly List<CartItemsDTO> Cart = [];

    public event Action? OnChange;

    public void Add(MenuItemDTO menuItem)
    {
        if (Cart.Any(i => i.MenuItemId == menuItem.Id))
        {
            var existingItem = Cart.First(i => i.MenuItemId == menuItem.Id);
            existingItem.Quantity++;
        }
        else
        {
            var item = new CartItemsDTO
            {
                MenuItemId = menuItem.Id,
                Name = menuItem.Name,
                Price = menuItem.Price,
                Quantity = 1
            };
            Cart.Add(item);
        }

        NotifyStateChanged();
    }

    public void DecreaseQuantity(int menuItemId)
    {
        var item = Cart.FirstOrDefault(x => x.MenuItemId == menuItemId);
        if (item is not null)
        {
            item.Quantity--;
            if (item.Quantity <= 0)
            {
                Cart.Remove(item);
            }
            NotifyStateChanged();
        }
    }

    public void IncreaseQuantity(int menuItemId)
    {
        var item = Cart.FirstOrDefault(x => x.MenuItemId == menuItemId);
        if (item is not null)
        {
            item.Quantity++;
            NotifyStateChanged();
        }
    }

    public void Remove(MenuItemDTO menuItem)
    {
        var item = Cart.FirstOrDefault(i => i.MenuItemId == menuItem.Id);
        if (item is not null)
        {
            Cart.Remove(item);
        }
        NotifyStateChanged();
    }

    public void Remove(int menuItemId)
    {
        var item = Cart.FirstOrDefault(x => x.MenuItemId == menuItemId);
        if (item is not null)
        {
            Cart.Remove(item);
            NotifyStateChanged();
        }
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }

}


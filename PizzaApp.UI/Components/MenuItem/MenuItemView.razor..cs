
using Microsoft.AspNetCore.Components;
using PizzaApp.Application.DTOs;
using PizzaApp.UI.Services;

namespace PizzaApp.UI.Components.Main;

public partial class MenuItem : ComponentBase, IDisposable
{
    [Inject] public required MenuItemService MenuItemService { get; set; }
    [Inject] public required CartService CartService { get; set; }
    [Inject] public required NavBarService NavBarService { get; set; }
    public List<MenuItemDTO> MenuItems { get; set; } = [];

    public string ErrorMessage { get; set; } = "";

    protected override async Task OnInitializedAsync()
    {
        NavBarService.OnChange += NavBarChanged;
        try
        {
            MenuItems = await MenuItemService.GetMenuItemsAsync("pizza");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            MenuItems = [];
        }
    }

    private async Task NavBarChanged(string activeTab)
    {
        Console.WriteLine("I changed");
        try
        {
            MenuItems = await MenuItemService.GetMenuItemsAsync(activeTab);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            MenuItems = [];
        }
        StateHasChanged();
    }

    private void HandleAddToCart(MenuItemDTO menuItem)
    {
        CartService.Add(menuItem);
    }

    public void Dispose()
    {
        NavBarService.OnChange -= NavBarChanged;
        GC.SuppressFinalize(this);
    }



}


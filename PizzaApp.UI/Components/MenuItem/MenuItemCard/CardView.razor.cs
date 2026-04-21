using Microsoft.AspNetCore.Components;
using PizzaApp.Application.DTOs;

namespace PizzaApp.UI.Components.Pizza.PizzaCard;
public partial class CardView : ComponentBase
{
    [Parameter]
    public required MenuItemDTO MenuItem { get; set; }

    [Parameter] public EventCallback<MenuItemDTO> OnAdd { get; set; }

    private async Task AddToCart()
    {
        await OnAdd.InvokeAsync(MenuItem);
    }
}
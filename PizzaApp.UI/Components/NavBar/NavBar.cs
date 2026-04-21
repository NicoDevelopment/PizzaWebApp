

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using PizzaApp.Application.DTOs;
using PizzaApp.UI.Services;
using PizzaApp.UI.State;

namespace PizzaApp.UI.Components.NavBar;

public partial class NavBar : ComponentBase, IDisposable
{
    [Inject] private NavBarService NavBarService { get; set; } = default!;
    [Inject] public required TokenService JwtokenService { get; set; }
    [Inject] public required IJSRuntime Jsscript { get; set; }
    [Inject] public required CustomerState CustomerState {get; set;}

    public required CustomerDTO? Customer { get; set; }

    private string ActiveTab { get; set; } = "pizza";

    public bool showLogin = false;

    public bool showOrderView = false;


    protected override void OnInitialized()
    {
        CustomerState.OnCustomerChange += HandleCustomerChanged;
    }

    private void HandleCustomerChanged()
    {
        Customer = CustomerState.CurrentCustomer;
        StateHasChanged();
    }

    private async Task NavigateToCategory(string category)
    {
        ActiveTab = category;
        await NavBarService.NotifyChange(category);
    }

    private string GetClass(string tab) => ActiveTab == tab ? "active" : "";

    private async Task ShowHideLogin()
    {
        showLogin = !showLogin;

        if (showLogin && Customer is not null)
        {
            Customer = null;
            CustomerState.ClearCustomer();
            await Jsscript.InvokeVoidAsync("storage.remove", "authToken");
        }
        StateHasChanged();
    }

    private void ShowHideOrders()
    {
        showOrderView = !showOrderView;
    }

    public void Dispose()
    {
        CustomerState.OnCustomerChange -= HandleCustomerChanged;
        GC.SuppressFinalize(this);
    }
}
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using PizzaApp.Application.DTOs;
using PizzaApp.UI.Services;
using PizzaApp.UI.State;

namespace PizzaApp.UI.Components.Order;

public partial class OrderView : ComponentBase, IDisposable
{
    [Inject] public required OrderService OrderService { get; set; }
    [Inject] public required IJSRuntime Jsscript { get; set; }
    [Inject] public required TokenService TokenService { get; set; }
    [Inject] public required CustomerState CustomerState { get; set; }
    [Parameter] public bool ShowOrderView { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }


    public CustomerDTO? Customer { get; set; } = default!;

    public List<OrderDTO> Orders { get; set; } = [];

    protected override void OnInitialized()
    {
        CustomerState.OnCustomerChange += HandleCustomerChange;
    }

    private async void HandleCustomerChange()
    {
        Customer = CustomerState.CurrentCustomer;
        if (Customer is not null)
        {
            Orders = await OrderService.GetCustomerOrdersAsync(Customer.Id);
        }
        StateHasChanged();
    }

    private async Task Close()
    {
        await OnClose.InvokeAsync();
    }

    public void Dispose()
    {
        CustomerState.OnCustomerChange -= HandleCustomerChange;
        GC.SuppressFinalize(this);
    }
}
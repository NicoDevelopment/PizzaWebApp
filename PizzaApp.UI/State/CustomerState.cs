using PizzaApp.Application.DTOs;
using PizzaApp.UI.Services;

namespace PizzaApp.UI.State;

public class CustomerState(TokenService JwtokenService)
{
    public CustomerDTO? CurrentCustomer { get; set; }

    public event Action? OnCustomerChange;

    public void SetCustomer(CustomerDTO? customer)
    {
        CurrentCustomer = customer;
        NotifyStateChanged();
    }

    public void ClearCustomer()
    {
        CurrentCustomer = null;
        NotifyStateChanged();
    }

    public async Task OnInitialiseAsync()
    {
        SetCustomer(await JwtokenService.GetCustomerFromToken());
    } 

    private void NotifyStateChanged() => OnCustomerChange?.Invoke();
}
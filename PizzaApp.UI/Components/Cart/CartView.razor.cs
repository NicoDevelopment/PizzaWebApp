using Microsoft.AspNetCore.Components;
using PizzaApp.Application.DTOs;
using PizzaApp.UI.Models;
using PizzaApp.UI.Services;
using PizzaApp.UI.State;

namespace PizzaApp.UI.Components.Cart;

public partial class CartView : ComponentBase, IDisposable
{
    [Inject] public required CartService CartService { get; set; }
    [Inject] public required OrderService OrderService { get; set; }
    [Inject] public required NotificationService NotificationService { get; set; }
    [Inject] public required TokenService TokenService { get; set; }
    [Inject] public required CustomerState CustomerState { get; set; }
    [Inject] public required PaymentService PaymentService { get; set; }
    [Inject] public required NavigationManager Navigation { get; set; }

    public List<CartItemsDTO> Cart { get; set; } = [];
    public CreateOrderDTO CreateOrderDto { get; set; } = new CreateOrderDTO();
    public CustomerDTO? Customer { get; set; } = default!;

    protected override void OnInitialized()
    {
        Cart = CartService.Cart;
        CartService.OnChange += StateHasChanged;
        CustomerState.OnCustomerChange += HandleCustomerChanged;
    }

    public void HandleCustomerChanged()
    {
        Customer = CustomerState.CurrentCustomer;
        if (Customer is not null)
        {
            CreateOrderDto.DeliveringAddress = Customer.Address;
        }
        StateHasChanged();
    }

    private void IncreaseQuantity(int menuItemId)
    {
        CartService.IncreaseQuantity(menuItemId);
    }
    private void DecreaseQuantity(int menuItemId)
    {
        CartService.DecreaseQuantity(menuItemId);
    }
    private void Remove(int menuItemId)
    {
        CartService.Remove(menuItemId);
    }


    private async Task Pay()
    {

        var orderId = await PlaceOrder();
        if (orderId != 0)
        {
            var url = await PaymentService.CreateCheckout(orderId);
            if (!string.IsNullOrEmpty(url))
            {
                Navigation.NavigateTo(url, forceLoad: true);
            }
        }

    }

    private async Task<int> PlaceOrder()
    {
        try
        {
            var orderItems = Cart.Select(item => new Models.OrderItemDTO
            {
                MenuItemId = item.MenuItemId,
                Quantity = item.Quantity
            }).ToList();

            CreateOrderDto.CustomerId = Customer is not null ? Customer.Id : 0;
            CreateOrderDto.OrderItems = orderItems;

            var (isCreated, orderId) = await OrderService.CreateOrderAsync(CreateOrderDto);
            if (isCreated)
            {
                Cart.Clear();
                CreateOrderDto.DeliveringAddress = "";
                if (Customer is not null)
                {
                    CustomerState.SetCustomer(Customer);
                }
                await NotificationService.Success("Order placed successfully!");
                StateHasChanged();
                return orderId;
            }
            else
            {
                await NotificationService.Error("Failed to create order.");
                return 0;
            }
        }
        catch (Exception ex)
        {
            await NotificationService.Error("Failed to create order. " + ex.Message);
            Console.WriteLine(ex.Message);
            return 0;
        }

    }

    public void Dispose()
    {
        CartService.OnChange -= StateHasChanged;
        CustomerState.OnCustomerChange -= HandleCustomerChanged;
        GC.SuppressFinalize(this);
    }
}
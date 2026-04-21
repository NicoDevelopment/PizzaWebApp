
using Microsoft.AspNetCore.Components;
using PizzaApp.UI.Services;
using PizzaApp.UI.State;

namespace PizzaApp.UI.Components.Login;

public partial class LoginView
{
    [Parameter] public bool IsOpen { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }
    [Parameter] public EventCallback<bool> IsSignedIn { get; set; }

    [Inject] public required AuthService AuthService { get; set; }
    [Inject] public required NotificationService NotificationService { get; set; }
    [Inject] public required TokenService JwtokenService { get; set; }
    [Inject] public required CustomerState CustomerState {get; set;}


    private bool isLogin = true;
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";


    private async Task Submit()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await NotificationService.Error("All fields are required!");
            return;
        }

        if (isLogin)
        {
            await LogIn();
            return;
        }

        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Address))
        {
            await NotificationService.Error("All fields are required!");
            return;
        }

        await SignUp();
    }

    private async Task SignUp()
    {
        bool registered = await AuthService.Register(Email, Password, Name, Address);

        if (!registered)
        {
            await NotificationService.Error("Registration failed");
            return;
        }

        bool loggedIn = await AuthService.Login(Email, Password);

        if (!loggedIn)
        {
            await NotificationService.Error("Registered, but automatic login failed");
            await IsSignedIn.InvokeAsync(false);
            return;
        }
        CustomerState.SetCustomer(await JwtokenService.GetCustomerFromToken());
        ClearAllFields();
        await Close();

        await NotificationService.Success("Registered! You are logged in.");
        isLogin = true;

        await IsSignedIn.InvokeAsync(true);
    }

    private async Task LogIn()
    {
        bool successfullySignedIn = await AuthService.Login(Email, Password);

        if (successfullySignedIn)
        {
            isLogin = true;
            ClearAllFields();

            await Close();
            CustomerState.SetCustomer(await JwtokenService.GetCustomerFromToken());
            await NotificationService.Success("Logged in!");
        }
        else
        {
            await NotificationService.Error("Login failed");
        }
    }

    private void ToggleMode()
    {
        isLogin = !isLogin;
    }

    private void ClearAllFields()
    {
        Email = Password = Name = Address = "";
    }

    private async Task Close()
    {
        await OnClose.InvokeAsync();
    }
}

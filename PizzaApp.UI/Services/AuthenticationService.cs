using Microsoft.JSInterop;

namespace PizzaApp.UI.Services;

public class AuthService(IHttpClientFactory factory, IJSRuntime js)
{
    private readonly HttpClient http = factory.CreateClient("PizzaAPI");
    public string? Token { get; private set; }

    public async Task<bool> Login(string email, string password)
    {
        var response = await http.PostAsJsonAsync("authentication/login", new
        {
            email,
            password
        });

        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

        Token = result?.Token;
        await js.InvokeVoidAsync("storage.set", "authToken", Token);

        return true;
    }

    public async Task<bool> Register(string email, string password, string name, string address)
    {

        var response = await http.PostAsJsonAsync("authentication/register", new
        {
            email,
            password,
            name,
            address
        });

        return response.IsSuccessStatusCode;
    }

    private class LoginResponse
    {
        public string Token { get; set; } = "";
    }
}
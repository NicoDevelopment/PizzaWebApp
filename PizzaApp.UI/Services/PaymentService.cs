namespace PizzaApp.UI.Services;

public class PaymentService(IHttpClientFactory factory)
{
    private readonly HttpClient http = factory.CreateClient("PizzaAPI");
    public async Task<string?> CreateCheckout(int customerId)
    {
        var response = await http.PostAsync($"StripePayment/create-checkout/{customerId}", null);


        Console.WriteLine($"Check out returns - {http.BaseAddress}  - {response}");

        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<CheckoutResponse>();

        return result?.Url;
    }

    private class CheckoutResponse
    {
        public string Url { get; set; } = "";
    }
}
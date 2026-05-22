using System.Text.Json;
using System.Text.Json.Serialization;
using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;
using PizzaApp.UI.Models;

namespace PizzaApp.UI.Services;

public class OrderService(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient http = httpClientFactory.CreateClient("PizzaAPI");
    private JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    public async Task<List<OrderDTO>> GetOrdersAsync()
    {
        var response = await http.GetFromJsonAsync<ApiResponse<List<OrderDTO>>>("order");

        return response?.Data ?? [];
    }

    public async Task<List<OrderDTO>> GetCustomerOrdersAsync(int customerId)
    {
        var response = await http.GetAsync($"order/customer/{customerId}");
        var rawJson = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        return JsonSerializer.Deserialize<ApiResponse<List<OrderDTO>>>(rawJson, Options)?.Data ?? [];
    }

    public async Task<(bool, int)> CreateOrderAsync(CreateOrderDTO order)
    {
        var response = await http.PostAsJsonAsync("order", order);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();

        return (response.IsSuccessStatusCode, result.Data);
    }
}
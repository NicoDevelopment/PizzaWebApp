using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;
using PizzaApp.UI.Models;

namespace PizzaApp.UI.Services;

public class OrderService(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient http = httpClientFactory.CreateClient("PizzaAPI");
    public async Task<List<OrderDTO>> GetOrdersAsync()
    {
        var response = await http.GetFromJsonAsync<ApiResponse<List<OrderDTO>>>("order");

        return response?.Data ?? [];
    }

    public async Task<List<OrderDTO>> GetCustomerOrdersAsync(int customerId)
    {
        var response = await http.GetFromJsonAsync<ApiResponse<List<OrderDTO>>>($"order/customer/{customerId}");

        return response?.Data ?? [];
    }

    public async Task<bool> CreateOrderAsync(CreateOrderDTO order)
    {
        var response = await http.PostAsJsonAsync("order", order);
        
        return response.IsSuccessStatusCode;
    }
}
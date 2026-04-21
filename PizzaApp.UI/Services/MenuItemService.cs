using PizzaApp.API.Contracts;
using PizzaApp.Application.DTOs;

namespace PizzaApp.UI.Services;
public class MenuItemService(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient http = httpClientFactory.CreateClient("PizzaAPI");

    public async Task<List<MenuItemDTO>> GetMenuItemsAsync(string category)
    {
        var response = await http.GetFromJsonAsync<ApiResponse<List<MenuItemDTO>>>($"menuitem/category/{category}");
        return response?.Data ?? [];
    }
}
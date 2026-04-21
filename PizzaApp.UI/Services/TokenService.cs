using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.JSInterop;
using PizzaApp.Application.DTOs;

namespace PizzaApp.UI.Services;

public class TokenService(IJSRuntime Jsscript)
{
    public async Task<CustomerDTO?> GetCustomerFromToken()
    {
        var token = await Jsscript.InvokeAsync<string>("localStorage.getItem", "authToken");

        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        return new CustomerDTO()
        {
            Id = int.Parse(jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value),
            Name = jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value,
            Address = jwt.Claims.First(c => c.Type == ClaimTypes.StreetAddress).Value,
            Email = jwt.Claims.First(c => c.Type == ClaimTypes.Email).Value,
        };
    }
}
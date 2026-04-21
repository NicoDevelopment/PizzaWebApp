using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaApp.Application.DTOs;
using PizzaApp.Domain.Entities;
using PizzaApp.Infrastructure.Auth;
using PizzaApp.Infrastructure.Persistence;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthenticationController(DatabaseContext context, JwtokenService jwtokenService) : ControllerBase
{
   
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDTO request)
    {
        var customer = new Customer
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Name = request.Name,
            Address = request.Address
        };

        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDTO request)
    {
        var customer = await context.Customers
            .FirstOrDefaultAsync(x => x.Email.Equals(request.Email));

        if (customer is null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash))
        {
            return Unauthorized("Invalid credentials");
        }

        var token = jwtokenService.GenerateToken(customer);

        return Ok(new { token });
    }
}
using System.Text.Json;
using PizzaApp.Application.Behaviours;

public class ExceptionMiddleware(RequestDelegate next)
{

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, ValidationException ex)
    {

        context.Response.StatusCode = 400;
        context.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            message = "Validation error",
            errors = ex.Errors
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));

    }
}
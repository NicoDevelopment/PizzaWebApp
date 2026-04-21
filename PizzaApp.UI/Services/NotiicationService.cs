using Microsoft.AspNetCore.Components;
using PizzaApp.UI.Components.Notification;

namespace PizzaApp.UI.Services;
public class NotificationService
{
    public  Func<NotificationMessage, Task>? OnNotify;


    public Task Success(string message)
    {
        Console.WriteLine($"NotificationService: {message}");
        return Notify(new NotificationMessage
        {
            Message = message,
            Type = "success"
        });
    }

    public Task Error(string message)
    {
        return Notify(new NotificationMessage
        {
            Message = message,
            Type = "error"
        });
    }

    private Task Notify(NotificationMessage message)
    {
        return OnNotify?.Invoke(message) ?? Task.CompletedTask;
    }
}
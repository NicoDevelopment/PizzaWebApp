using Microsoft.AspNetCore.Components;
using PizzaApp.UI.Services;

namespace PizzaApp.UI.Components.Notification;

public partial class Notification : ComponentBase, IDisposable
{
    [Inject] public required NotificationService NotificationService { get; set; }
    public List<NotificationMessage> notifications = [];

    protected override void OnInitialized()
    {
        NotificationService.OnNotify += ShowNotification;
    }

    private async Task ShowNotification(NotificationMessage message)
    {
        notifications.Add(message);
        await InvokeAsync(StateHasChanged);

        await Task.Delay(3000);

        notifications.Remove(message);
        await InvokeAsync(StateHasChanged);

    }


    public void Dispose()
    {
        Console.WriteLine("Notification component disposed and unsubscribed from notifications.");
        NotificationService.OnNotify -= ShowNotification;
        GC.SuppressFinalize(this);
    }
}
namespace PizzaApp.UI.Services;
public class NavBarService
{
    public Func<string,Task>? OnChange;
    public Task NotifyChange(string activeTab)
    {
        return OnChange?.Invoke(activeTab) ?? Task.CompletedTask;
    }
}
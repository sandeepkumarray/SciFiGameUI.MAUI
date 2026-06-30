namespace SciFiGameUI.MAUI.Services;


public class NavigationService : INavigationService
{
    public string CurrentPage { get; private set; } = "Dashboard";
    public event EventHandler<string>? Navigated;
    public void Navigate(string page) { CurrentPage = page; Navigated?.Invoke(this, page); }
}
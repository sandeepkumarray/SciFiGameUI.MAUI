namespace SciFiGameUI.MAUI.Services;

public interface INavigationService
{
    string CurrentPage { get; }
    void Navigate(string page);
    event EventHandler<string> Navigated;
}
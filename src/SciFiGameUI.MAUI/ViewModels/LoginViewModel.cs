using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Services;
using SciFiGameUI.MAUI.Views;
using System.Windows;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class LoginViewModel(IPlayerDataService pd, IServiceProvider services) : ViewModelBase
{
    [ObservableProperty]
    private string _username = pd.GetCurrentPlayer().Username;
    [ObservableProperty]
    private string _password = "string.Empty";
    [ObservableProperty]
    private string _errorMessage = string.Empty;
    [ObservableProperty]
    private bool _isLoading;

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Username)) { ErrorMessage = "AGENT ID REQUIRED"; return; }
        if (string.IsNullOrWhiteSpace(Password)) { ErrorMessage = "AUTH CODE REQUIRED"; return; }
        IsLoading = true;

        IsLoading = true;
        await Task.Delay(800);
        if (pd.ValidateLogin(Username, Password))
        {
            IsLoading = false;

            //var shell = services.GetRequiredService<AppShell>();

            //var window = Application.Current?.Windows.FirstOrDefault();
            //if (window is not null)
            //    window.Page = shell;

            await Shell.Current.GoToAsync("//loaderpage");

            //(services.GetService(typeof(LoaderView)) as LoaderView)?.Show();
            //Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault()?.Close();
        }
        else { IsLoading = false; ErrorMessage = "ACCESS DENIED — INVALID CREDENTIALS"; }
    }
}
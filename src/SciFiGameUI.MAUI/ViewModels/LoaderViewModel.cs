using CommunityToolkit.Mvvm.ComponentModel;
using SciFiGameUI.MAUI.Views;
using System.Windows;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class LoaderViewModel(IServiceProvider services) : ViewModelBase
{
    [ObservableProperty] private int _progress = 46;
    [ObservableProperty] private string _statusText = "INITIALIZING SYSTEMS...";

    private static readonly string[] Messages =
    [
        "INITIALIZING SYSTEMS...",
        "LOADING NEURAL PROTOCOLS...",
        "SYNCING FACTION DATA...",
        "DECRYPTING MISSION ARCHIVES...",
        "CALIBRATING WEAPONS ARRAY...",
        "ESTABLISHING SECURE CHANNEL...",
        "LOADING PLAYER PROFILE...",
        "SYSTEM ONLINE"
        ];

    public async Task StartLoadingAsync()
    {
        for (int i = 46; i <= 100; i += 2)
        {
            await Task.Delay(70);
            Progress = i;
            StatusText = Messages[Math.Min(i / 14, Messages.Length - 1)];
        }
        await Task.Delay(400);
        await Application.Current.Dispatcher.DispatchAsync(async () =>
        {
            await Shell.Current.GoToAsync("//mainpage");
        });
    }
}
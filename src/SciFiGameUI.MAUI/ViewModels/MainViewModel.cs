using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls.Shapes;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using SciFiGameUI.MAUI.Views;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly INavigationService _nav;
    private readonly IServiceProvider services;
    [ObservableProperty] private string _currentPage = "Dashboard";
    [ObservableProperty] private PlayerModel _player;
    [ObservableProperty] private string _notificationMessage = string.Empty;
    [ObservableProperty] private bool _hasNotification;

    public MainViewModel(IServiceProvider services, INavigationService nav, IPlayerDataService pd)
    {
        _nav = nav;
        this.services = services;
        _player = pd.GetCurrentPlayer();
        nav.Navigated += (_, p) => CurrentPage = p;
    }
    [RelayCommand] private void Navigate(string page) => _nav.Navigate(page);

    [RelayCommand]
    private async void OpenPopup(string popupName)
    {
        ContentView popupContent = popupName switch
        {
            "SkillsView" => services.GetRequiredService<SkillsView>(),
            "InventoryView" => services.GetRequiredService<InventoryView>(),
            _ => new ContentView() { Content = new Label() { Text = "Coming Soon!!", HeightRequest=300, TextColor = Colors.Red, Margin = 5} },
        };

        var popupView = services.GetRequiredService<PopupContentView>();
        popupView.AttachContent(popupContent);

        var page = Application.Current!.Windows[0].Page!;
        await page.ShowPopupAsync(popupView, new PopupOptions
        {
            PageOverlayColor = (Color)Application.Current!.Resources["BgSurfaceColor"],
            CanBeDismissedByTappingOutsideOfPopup = false,
            Shape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(4),
                Stroke = (Color)Application.Current!.Resources["AccentColor"],
                StrokeThickness = 1
            }
        });
    }
}
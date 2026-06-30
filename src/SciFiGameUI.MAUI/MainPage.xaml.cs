using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls.Shapes;
using SciFiGameUI.MAUI.ViewModels;
using SciFiGameUI.MAUI.Views;

namespace SciFiGameUI.MAUI;

public partial class MainPage : ContentPage
{
    IServiceProvider _services;
    readonly IPopupService popupService;

    public MainPage(IServiceProvider services, IPopupService popupService, MainViewModel vm)
    {
        InitializeComponent();
        _services = services;
        this.popupService = popupService;

        BindingContext = vm;

        ShowPage("Dashboard");
    }
    private void ShowPage(string page)
    {
        PageHost.Content = page switch
        {
            "Dashboard" => _services.GetRequiredService<DashboardPage>(),
            //"Skills" => new SkillsView { DataContext = App.Services.GetService(typeof(SkillsViewModel)) },
            //"Inventory" => new InventoryView { DataContext = App.Services.GetService(typeof(InventoryViewModel)) },
            //"ItemDetails" => new ItemDetailsView { DataContext = App.Services.GetService<ItemDetailsViewModel>() },
            //"PlayerMods" => new PlayerModificationView { DataContext = App.Services.GetService<PlayerModificationViewModel>() },
            //"Market" => new MarketView { DataContext = App.Services.GetService(typeof(MarketViewModel)) },
            //"Admin" => new AdminView { DataContext = App.Services.GetService<AdminViewModel>() },
            //"Settings" => new SettingsView { DataContext = App.Services.GetService(typeof(SettingsViewModel)) },
            _ => null
        };
    }

    async void DisplaySkillsPopup(object? sender, EventArgs e)
    {
        await popupService.ShowPopupAsync<SkillsView>(Navigation, new PopupOptions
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

    private async void DisplayInventoryView(object sender, EventArgs e)
    {
        await popupService.ShowPopupAsync<InventoryView>(Navigation, new PopupOptions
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
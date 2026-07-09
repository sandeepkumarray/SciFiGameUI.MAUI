using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls.Shapes;
using SciFiGameUI.MAUI.ViewModels;
using SciFiGameUI.MAUI.Views;
using SciFiGameUI.MAUI.Views.PopUps;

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
        btnHome.IsVisible = false;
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
            "Market" => new MarketPage(),
            //"Admin" => new AdminView { DataContext = App.Services.GetService<AdminViewModel>() },
            "Settings" => _services.GetRequiredService<SettingsView>(),
            "Map" => _services.GetRequiredService<MapPageView>(),
            "Character" => _services.GetRequiredService<CharacterPage>(),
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

    private async void OnShowProfileMenuClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var popup = _services.GetRequiredService<ProfilePopup>();

        // Position the menu directly relative to the clicked button
        popup.AnchorX = button.AnchorX;
        popup.AnchorY = button.AnchorY;

        // Show the popup asynchronously to capture data passed back
        await this.ShowPopupAsync(popup, new PopupOptions
        {
            PageOverlayColor = (Color)Application.Current!.Resources["BgSurfaceColor"],
            CanBeDismissedByTappingOutsideOfPopup = true,
            Shape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(4),
                Stroke = (Color)Application.Current!.Resources["AccentColor"],
                StrokeThickness = 1
            }
        });
    }

    private void ShowMarketPage(object sender, EventArgs e)
    {
        btnHome.IsVisible = true;
        btnMarket.IsVisible = false;
        ShowPage("Market");
    }

    private void ShowHomePage(object sender, EventArgs e)
    {
        btnHome.IsVisible = false;
        btnMarket.IsVisible = true;
        ShowPage("Dashboard");
    }

    private void ShowSettingsPage(object sender, EventArgs e)
    {
        btnHome.IsVisible = false;
        btnMarket.IsVisible = true;
        ShowPage("Settings");
    }

    private void ShowMapPage(object sender, EventArgs e)
    {
        btnHome.IsVisible = false;
        btnMarket.IsVisible = true;
        ShowPage("Map");
    }

    private void ShowCharacterPage(object sender, EventArgs e)
    {
        btnHome.IsVisible = false;
        btnMarket.IsVisible = true;
        ShowPage("Character");
    }
}
using CommunityToolkit.Maui;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Repositories;
using SciFiGameUI.MAUI.Services;
using SciFiGameUI.MAUI.ViewModels;
using SciFiGameUI.MAUI.Views;
using SciFiGameUI.MAUI.Views.PopUps;
using System.Reflection;

namespace SciFiGameUI.MAUI;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("materialicons.ttf", "MaterialIcons");
                fonts.AddFont("game-icons.ttf", "GameIcons");
                fonts.AddFont("segmdl2.ttf", "SegMDL2");      // Windows only
                fonts.AddFont("fa-solid-900.ttf", "FASolid");  // Font Awesome
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif
        var a = Assembly.GetExecutingAssembly();
        using var stream = a.GetManifestResourceStream("appsettings.json");

        if (stream != null)
        {
            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();

            builder.Configuration.AddConfiguration(config);
        }

        // ── Paths ─────────────────────────────────────────────────────────────
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GameUI");
        var savePath = Path.Combine(appData, "savegame.json");
        var itemsPath = Path.Combine(appData, "item-definitions.json");

        // ── Repositories ──────────────────────────────────────────────────────
        builder.Services.AddSingleton<IPlayerRepository>(_ => new JsonPlayerRepository(savePath));
        builder.Services.AddSingleton<IItemRepository>(_ => new JsonItemRepository(itemsPath));

        // Services
        builder.Services.AddSingleton<ISaveGameService, SaveGameService>();
        builder.Services.AddSingleton<IPlayerService, PlayerService>();
        builder.Services.AddSingleton<IItemScalingService, ItemScalingService>();
        builder.Services.AddSingleton<ICustomizationService, CustomizationService>();
        builder.Services.AddSingleton<IAdminItemService, AdminItemService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<IPlayerDataService, PlayerDataService>();
        builder.Services.AddSingleton<IInventoryService, InventoryService>();
        builder.Services.AddSingleton<IMarketService, MarketService>();

        builder.Services.AddSingleton<AppShell>();

        // ViewModels
        builder.Services.AddTransient<SplashPageViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoaderViewModel>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<SkillsViewModel>();
        builder.Services.AddTransient<InventoryViewModel>();
        builder.Services.AddTransient<MarketViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<ItemDetailsViewModel>();
        builder.Services.AddTransient<PlayerModificationViewModel>();
        builder.Services.AddSingleton<MarketViewModel>();

        //builder.Services.AddTransientPopup<SkillsView>();
        builder.Services.AddTransientPopup<SkillUpgradePopup>();
        //builder.Services.AddTransientPopup<InventoryView>();
        builder.Services.AddTransientPopup<PopupContentView>();
        builder.Services.AddTransientPopup<ProfilePopup>();
        //builder.Services.AddTransientPopup<MarketPage>();

        // Windows
        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<LoaderPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<SettingsView>();
        builder.Services.AddTransient<SkillsView>();
        builder.Services.AddTransient<InventoryView>();
        builder.Services.AddTransient<MarketPage>();
        builder.Services.AddTransient<MapPageView>();
        builder.Services.AddTransient<CharacterPage>();

        return builder.Build();
	}
}
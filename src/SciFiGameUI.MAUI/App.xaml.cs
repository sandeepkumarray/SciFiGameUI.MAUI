using Microsoft.Extensions.DependencyInjection;
using SciFiGameUI.MAUI.ViewModels;
using SciFiGameUI.MAUI.Views;

namespace SciFiGameUI.MAUI;

public partial class App : Application
{
    private readonly IServiceProvider _services;
    public App(IServiceProvider services)
	{
		InitializeComponent();
		_services = services;

	}

	protected override Window CreateWindow(IActivationState? activationState)
    {
        var splashPage = _services.GetRequiredService<SplashPage>();

        var window = new Window(new NavigationPage(splashPage));

        window.Created += async (_, _) =>
        {
            // ── Paths ─────────────────────────────────────────────────────────────
            var appData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "GameUI");
            var savePath = Path.Combine(appData, "savegame.json");
            var itemsPath = Path.Combine(appData, "item-definitions.json");
            //var itemsPath = Path.Combine(FileSystem.AppDataDirectory, "item-definitions.json");

            // Seed item-definitions.json from embedded resource on first run
            await SeedItemDefinitionsAsync(itemsPath);
        };
        return window;
    }

    // ── Copy bundled seed data to %AppData%/GameUI on first run ───────────────
    private static async System.Threading.Tasks.Task SeedItemDefinitionsAsync(string dest)
    {
        if (File.Exists(dest)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(dest)!);

        var asm = typeof(App).Assembly;
        var resName = "SciFiGameUI.MAUI.Data.item-definitions.json";
        using var stream = asm.GetManifestResourceStream(resName);
        if (stream == null) return;

        using var fs = File.Create(dest);
        await stream.CopyToAsync(fs);
    }
}
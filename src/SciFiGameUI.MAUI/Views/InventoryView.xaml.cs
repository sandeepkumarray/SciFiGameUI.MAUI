using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using MauiSize = Microsoft.Maui.Graphics.Size; // alias for safety
using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views;

public partial class InventoryView : ContentView
{
    private readonly Dictionary<Entry, Border> _entryBorderMap = new();

    public InventoryView(InventoryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        //_entryBorderMap[SearchEntry] = SearchBorder;

        // ── Fix 1: use Opened event instead of OnAppearing ──
        //this.Opened += InventoryView_Opened;
    }


    // ── Entry animation ───────────────────────────────────────────────

    private async void InventoryView_Opened(object? sender, EventArgs e)
    {
        PopupCard.Opacity = 0;
        PopupCard.TranslationY = 32;

        await Task.WhenAll(
            PopupCard.FadeTo(1, 400, Easing.CubicOut),
            PopupCard.TranslateTo(0, 0, 400, Easing.CubicOut));
    }
    // ── Dismiss ───────────────────────────────────────────────────────

    private async void CloseButton_Clicked(object sender, EventArgs e)
        => await DismissAsync();

    private async void Backdrop_Tapped(object sender, TappedEventArgs e)
        => await DismissAsync();

    private void Card_Tapped(object sender, TappedEventArgs e) { /* absorb */ }

    private async Task DismissAsync()
    {
        await Task.WhenAll(
            PopupCard.FadeTo(0, 200, Easing.CubicIn),
            PopupCard.TranslateTo(0, 16, 200, Easing.CubicIn));
        //await CloseAsync();
    }

    // ── Search entry focus glow ───────────────────────────────────────

    private void Entry_Focused(object sender, FocusEventArgs e)
    {
        if (sender is not Entry entry) return;
        if (!_entryBorderMap.TryGetValue(entry, out var border)) return;
        border.Stroke = (Color)Application.Current!.Resources["AccentColor"];
        border.Shadow = new Shadow
        {
            Brush = (Color)Application.Current.Resources["AccentColor"],
            Offset = new Point(0, 0),
            Radius = 8,
            Opacity = 0.4f
        };
    }

    private void Entry_Unfocused(object sender, FocusEventArgs e)
    {
        if (sender is not Entry entry) return;
        if (!_entryBorderMap.TryGetValue(entry, out var border)) return;
        border.Stroke = (Color)Application.Current!.Resources["BorderColor"];
        border.Shadow = null;
    }
}
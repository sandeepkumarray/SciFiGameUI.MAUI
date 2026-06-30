using SciFiGameUI.MAUI.Controls;
using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views;

public partial class LoginPage : ContentPage
{
    private const double DesktopBreakpoint = 600;   // px — switch to card mode
    private const double CardMaxWidth = 420;   // card width on desktop
    private const double CardMinHeight = 520;   // card min height on desktop

    // ── Loading Dot Animation ──────────────────────────────────────────
    private CancellationTokenSource? _loadingCts;
    // Tracks which Border wraps the focused Entry for stroke swap
    private readonly Dictionary<Entry, Border> _entryBorderMap = new();
    private bool _isDesktop;

    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // Map each Entry to its wrapper Border for focus styling
        _entryBorderMap[UsernameEntry] = UsernameBorder;
        _entryBorderMap[PasswordEntry] = PasswordBorder;

        // Scanline overlay drawable
        ScanlineOverlay.Drawable = new ScanlineDrawable();

        // Drag-to-move on desktop
        SetupDragHandle();

        // Pulse the loading dots when IsLoading is active
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(LoginViewModel.IsLoading))
                ToggleLoadingAnimation(vm.IsLoading);
        };
    }

    // ── Focus Border Swap ──────────────────────────────────────────────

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


    private void ToggleLoadingAnimation(bool isLoading)
    {
        _loadingCts?.Cancel();
        _loadingCts = new CancellationTokenSource();

        if (!isLoading)
        {
            LoadDot.Opacity = 1;
            return;
        }

        var token = _loadingCts.Token;
        // Pulse the dots while loading
        Task.Run(async () =>
        {
            var dots = new[] { "●", "● ●", "● ● ●" };
            int i = 0;
            while (!token.IsCancellationRequested)
            {
                var dot = dots[i++ % dots.Length];
                MainThread.BeginInvokeOnMainThread(() => LoadDot.Text = dot);
                await Task.Delay(300, token).ContinueWith(_ => { });
            }
        }, token);
    }

    // ── Close Button ──────────────────────────────────────────────────

    private void CloseButton_Click(object sender, EventArgs e)
    {
#if WINDOWS
        Application.Current?.Quit();
#else
        // On mobile — navigate back or close modal
        Navigation.PopModalAsync();
#endif
    }

    // ── Drag Handle (Window Move on Desktop) ──────────────────────────

    private void SetupDragHandle()
    {
#if WINDOWS
        var drag = new PanGestureRecognizer();
        drag.PanUpdated += OnWindowDrag;
        LoginCard.GestureRecognizers.Add(drag);
#endif
    }

    private void RootGrid_SizeChanged(object sender, EventArgs e)
    {
        double w = RootGrid.Width;
        double h = RootGrid.Height;

        if (w <= 0 || h <= 0) return;

        bool isDesktop = w >= DesktopBreakpoint;

        // Only reconfigure when breakpoint crosses — avoids thrashing on resize
        if (isDesktop == _isDesktop) return;
        _isDesktop = isDesktop;

        ApplyLayout(w, h, isDesktop);
    }

    private void ApplyLayout(double pageWidth, double pageHeight, bool isDesktop)
    {
        if (isDesktop)
            ApplyDesktopLayout(pageWidth, pageHeight);
        else
            ApplyMobileLayout();
    }

    private void ApplyDesktopLayout(double pageWidth, double pageHeight)
    {
        // Card: fixed max width, centred, rounded corners
        LoginCard.HorizontalOptions = LayoutOptions.Center;
        LoginCard.VerticalOptions = LayoutOptions.Center;
        LoginCard.WidthRequest = Math.Min(CardMaxWidth, pageWidth - 64);
        LoginCard.MinimumHeightRequest = CardMinHeight;

        // Round corners
        CardCorners.CornerRadius = new CornerRadius(16);

        // Show close button on desktop
        CloseButton.IsVisible = true;

        // Padding around card
        AdaptiveGrid.Padding = new Thickness(24);
        AdaptiveGrid.MinimumHeightRequest = pageHeight;

        // Smaller inner margin on narrow desktop
        ContentGrid.Margin = pageWidth < 700
            ? new Thickness(24, 32, 24, 32)
            : new Thickness(40, 40, 40, 40);
    }

    private void ApplyMobileLayout()
    {
        // Card: fills full screen, no card chrome
        LoginCard.HorizontalOptions = LayoutOptions.Fill;
        LoginCard.VerticalOptions = LayoutOptions.Fill;
        LoginCard.WidthRequest = -1;   // auto
        LoginCard.MinimumHeightRequest = -1;

        // No corner radius on mobile — full bleed
        CardCorners.CornerRadius = new CornerRadius(0);

        // Hide close button on mobile
        CloseButton.IsVisible = false;

        // No outer padding
        AdaptiveGrid.Padding = new Thickness(0);
        AdaptiveGrid.MinimumHeightRequest = -1;

        // Comfortable inner margin
        ContentGrid.Margin = new Thickness(24, 48, 24, 32);
    }

#if WINDOWS
    private void OnWindowDrag(object? sender, PanUpdatedEventArgs e)
    {
        if (e.StatusType != GestureStatus.Running) return;

        var window = Application.Current?.Windows.FirstOrDefault();
        if (window is null) return;

        window.X += e.TotalX;
        window.Y += e.TotalY;
    }
#endif
}
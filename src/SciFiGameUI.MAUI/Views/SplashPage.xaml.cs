using SciFiGameUI.MAUI.Controls;
using SciFiGameUI.MAUI.ViewModels;

namespace SciFiGameUI.MAUI.Views;

public partial class SplashPage : ContentPage
{
    private readonly SplashPageViewModel _vm;
    private readonly SplashDrawable _drawable = new();
    private CancellationTokenSource _cts = new();
    private bool _trackReady;

    public SplashPage(SplashPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
        SpinnerView.Drawable = _drawable;

        // Reposition spinner centre when page resizes
        RootGrid.SizeChanged += OnRootSizeChanged;

        // Sync progress fill when Progress property changes
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SplashPageViewModel.Progress))
                UpdateProgressFill(vm.Progress, animated: true);
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Pull theme colors into drawable
        if (Application.Current?.Resources is ResourceDictionary res)
        {
            if (res.TryGetValue("AccentBrush", out var accent) && accent is Color ac)
                _drawable.AccentColor = ac;

            if (res.TryGetValue("BorderBrush", out var border) && border is Color bc)
                _drawable.BorderColor = bc;
        }

        _cts = new CancellationTokenSource();
        StartSpinnerAnimation(_cts.Token);
        StartStatusPulse(_cts.Token);
        // ── Start the loading sequence ────────────────────────────
        await _vm.StartLoadingAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _cts.Cancel();
    }

    // ── Layout ────────────────────────────────────────────────────────

    private void OnRootSizeChanged(object? sender, EventArgs e)
    {
        if (RootGrid.Width <= 0 || RootGrid.Height <= 0) return;

        // Tell drawable where to centre the spinner
        // Centre of the top row = full page centre minus bottom bar height
        double bottomBarHeight = ProgressTrack.Height + 80; // approx
        _drawable.Centre = new PointF(
            (float)(RootGrid.Width / 2),
            (float)((RootGrid.Height - bottomBarHeight) / 2));

        SpinnerView.Invalidate();
    }

    private void ProgressTrack_SizeChanged(object sender, EventArgs e)
    {
        if (ProgressTrack.Width <= 0) return;
        _trackReady = true;

        if (BindingContext is SplashPageViewModel vm)
            UpdateProgressFill(vm.Progress, animated: false);
    }

    // ── Progress fill ─────────────────────────────────────────────────

    private void UpdateProgressFill(double progress, bool animated)
    {
        if (!_trackReady || ProgressTrack.Width <= 0) return;

        double targetWidth = Math.Clamp(progress / 100.0, 0, 1) * ProgressTrack.Width;

        if (animated)
        {
            double startWidth = ProgressFill.WidthRequest > 0 ? ProgressFill.WidthRequest : 0;
            new Animation(
                t => ProgressFill.WidthRequest = startWidth + (targetWidth - startWidth) * t,
                0, 1, Easing.CubicOut)
            .Commit(this, "ProgressAnim", length: 400,
                finished: (_, _) => ProgressFill.WidthRequest = targetWidth);
        }
        else
        {
            ProgressFill.WidthRequest = targetWidth;
        }
    }

    // ── Spinner animation loop ─────────────────────────────────────────

    private void StartSpinnerAnimation(CancellationToken token)
    {
        Task.Run(async () =>
        {
            const int TargetFps = 120;
            const int FrameMs = 1000 / TargetFps;  // 8ms
            const double ForwardDegsPerSec = 300.0;  // ← full rotation in 1.2s (was ~1.8s)
            const double ReverseDegsPerSec = 180.0;  // ← counter arc half speed

            var lastTick = DateTime.UtcNow;

            while (!token.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;
                double dt = (now - lastTick).TotalSeconds;  // real elapsed time
                lastTick = now;

                // Delta-time based: speed stays consistent even if frames drop
                _drawable.ForwardAngle = (_drawable.ForwardAngle + ForwardDegsPerSec * dt) % 360;
                _drawable.ReverseAngle = (_drawable.ReverseAngle - ReverseDegsPerSec * dt + 360) % 360;

                MainThread.BeginInvokeOnMainThread(() => SpinnerView.Invalidate());

                try { await Task.Delay(FrameMs, token); }
                catch (TaskCanceledException) { break; }
            }
        }, token);
    }

    // ── Status text pulse ─────────────────────────────────────────────

    private void StartStatusPulse(CancellationToken token)
    {
        Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                // Fade up
                for (int i = 0; i <= 20; i++)
                {
                    if (token.IsCancellationRequested) return;
                    double opacity = 0.4 + (0.6 * i / 20.0);
                    MainThread.BeginInvokeOnMainThread(() => StatusLabel.Opacity = opacity);
                    try { await Task.Delay(40, token); } catch { return; }
                }
                // Fade down
                for (int i = 20; i >= 0; i--)
                {
                    if (token.IsCancellationRequested) return;
                    double opacity = 0.4 + (0.6 * i / 20.0);
                    MainThread.BeginInvokeOnMainThread(() => StatusLabel.Opacity = opacity);
                    try { await Task.Delay(40, token); } catch { return; }
                }
            }
        }, token);
    }
}
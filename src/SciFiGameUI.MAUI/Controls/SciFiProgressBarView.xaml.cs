namespace SciFiGameUI.MAUI.Controls;

public partial class SciFiProgressBarView : ContentView
{
    // ── Existing Bindable Properties ───────────────────────────────────

    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(nameof(Progress), typeof(double), typeof(SciFiProgressBarView),
            defaultValue: 0.0,
            propertyChanged: OnProgressChanged,
            coerceValue: (_, v) => Math.Clamp((double)v, 0.0, 1.0));

    public static readonly BindableProperty ProgressColorProperty =
        BindableProperty.Create(nameof(ProgressColor), typeof(Color), typeof(SciFiProgressBarView),
            defaultValue: Colors.DodgerBlue,
            propertyChanged: OnProgressColorChanged);

    public static readonly BindableProperty TrackColorProperty =
        BindableProperty.Create(nameof(TrackColor), typeof(Color), typeof(SciFiProgressBarView),
            defaultValue: Color.FromArgb("#33FFFFFF"));

    public static readonly BindableProperty BarHeightProperty =
        BindableProperty.Create(nameof(BarHeight), typeof(double), typeof(SciFiProgressBarView),
            defaultValue: 6.0);

    public static readonly BindableProperty AnimatedProperty =
        BindableProperty.Create(nameof(Animated), typeof(bool), typeof(SciFiProgressBarView),
            defaultValue: true);

    // ── NEW: Raw Value Properties ──────────────────────────────────────

    /// <summary>
    /// Current value (e.g. Experience, HealthPoints, EnergyPoints).
    /// Progress ratio is auto-calculated as Value / MaxValue.
    /// Takes priority over the Progress property when MaxValue > 0.
    /// </summary>
    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(double), typeof(SciFiProgressBarView),
            defaultValue: 0.0,
            propertyChanged: OnValueOrMaxChanged);

    /// <summary>
    /// Maximum value (e.g. ExperienceToNextLevel, MaxHealthPoints).
    /// </summary>
    public static readonly BindableProperty MaxValueProperty =
        BindableProperty.Create(nameof(MaxValue), typeof(double), typeof(SciFiProgressBarView),
            defaultValue: 100.0,
            propertyChanged: OnValueOrMaxChanged);

    // ── CLR Properties ─────────────────────────────────────────────────

    /// <summary>Direct 0.0–1.0 ratio. Ignored when MaxValue > 0 and Value is bound.</summary>
    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public Color ProgressColor
    {
        get => (Color)GetValue(ProgressColorProperty);
        set => SetValue(ProgressColorProperty, value);
    }

    public Color TrackColor
    {
        get => (Color)GetValue(TrackColorProperty);
        set => SetValue(TrackColorProperty, value);
    }

    public double BarHeight
    {
        get => (double)GetValue(BarHeightProperty);
        set => SetValue(BarHeightProperty, value);
    }

    public bool Animated
    {
        get => (bool)GetValue(AnimatedProperty);
        set => SetValue(AnimatedProperty, value);
    }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double MaxValue
    {
        get => (double)GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    // ── Computed Ratio ─────────────────────────────────────────────────

    /// <summary>
    /// Returns the effective 0.0–1.0 fill ratio.
    /// Uses Value/MaxValue when MaxValue > 0, otherwise falls back to Progress.
    /// </summary>
    private double EffectiveProgress =>
        MaxValue > 0
            ? Math.Clamp(Value / MaxValue, 0.0, 1.0)
            : Math.Clamp(Progress, 0.0, 1.0);

    // ── State ──────────────────────────────────────────────────────────

    private bool _layoutReady;

    // ── Constructor ────────────────────────────────────────────────────

    public SciFiProgressBarView()
    {
        InitializeComponent();
        TrackBorder.SizeChanged += OnTrackSizeChanged;
    }

    // ── Layout Trigger ─────────────────────────────────────────────────

    private void OnTrackSizeChanged(object? sender, EventArgs e)
    {
        if (TrackBorder.Width <= 0) return;

        _layoutReady = true;
        ApplyFillWidth(animated: false);
    }

    // ── Property Change Callbacks ──────────────────────────────────────

    private static void OnProgressChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is SciFiProgressBarView view)
            view.ScheduleOrApply();
    }

    private static void OnValueOrMaxChanged(BindableObject bindable, object oldValue, object newValue)
    {
        // Called when either Value or MaxValue changes —
        // recalculates ratio and redraws the fill.
        if (bindable is SciFiProgressBarView view)
            view.ScheduleOrApply();
    }

    private static void OnProgressColorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is SciFiProgressBarView view && view.FillBorder.Shadow is Shadow shadow)
            shadow.Brush = (Color)newValue;
    }

    // ── Schedule or Apply ──────────────────────────────────────────────

    private void ScheduleOrApply()
    {
        if (_layoutReady)
        {
            ApplyFillWidth(animated: Animated);
        }
        else
        {
            // Layout not ready — retry after current layout pass completes
            Dispatcher.Dispatch(() =>
            {
                if (TrackBorder.Width > 0)
                {
                    _layoutReady = true;
                    ApplyFillWidth(animated: false);
                }
            });
        }
    }

    // ── Core Render ────────────────────────────────────────────────────

    private void ApplyFillWidth(bool animated)
    {
        double trackWidth = TrackBorder.Width;
        if (trackWidth <= 0) return;

        double targetWidth = Math.Max(0, trackWidth * EffectiveProgress);

        if (animated)
        {
            double startWidth = FillBorder.WidthRequest > 0
                ? FillBorder.WidthRequest
                : 0;

            this.CancelAnimations();

            new Animation(
                t => FillBorder.WidthRequest = startWidth + (targetWidth - startWidth) * t,
                start: 0, end: 1,
                easing: Easing.CubicOut)
            .Commit(this, "FillAnim", length: 350,
                finished: (_, _) => FillBorder.WidthRequest = targetWidth);
        }
        else
        {
            this.CancelAnimations();
            FillBorder.WidthRequest = targetWidth;
        }
    }

    // ── CollectionView / DataTemplate recycling ────────────────────────

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        _layoutReady = false;

        Dispatcher.Dispatch(() =>
        {
            if (TrackBorder.Width > 0)
            {
                _layoutReady = true;
                ApplyFillWidth(animated: false);
            }
        });
    }

    // ── Cleanup ────────────────────────────────────────────────────────

    protected override void OnHandlerChanging(HandlerChangingEventArgs args)
    {
        base.OnHandlerChanging(args);
        if (args.NewHandler is null)
        {
            TrackBorder.SizeChanged -= OnTrackSizeChanged;
            _layoutReady = false;
        }
    }
}
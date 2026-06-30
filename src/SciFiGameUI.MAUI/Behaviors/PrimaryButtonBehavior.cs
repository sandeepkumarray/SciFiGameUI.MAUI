using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Behaviors
{
    /// <summary>
    /// Attaches hover glow + press scale animations to a Button styled with PrimaryButton.
    /// Works on all MAUI targets. Pointer events (hover) are Windows/macOS only.
    /// </summary>
    public class PrimaryButtonBehavior : Behavior<Button>
    {
        // ── Bindable Properties ───────────────────────────────────────────

        public static readonly BindableProperty HoverColorProperty =
            BindableProperty.Create(nameof(HoverColor), typeof(Color),
                typeof(PrimaryButtonBehavior), defaultValue: Color.FromArgb("#FF00BFFF"));

        public static readonly BindableProperty NormalColorProperty =
            BindableProperty.Create(nameof(NormalColor), typeof(Color),
                typeof(PrimaryButtonBehavior), defaultValue: Color.FromArgb("#FF0080AA"));

        public static readonly BindableProperty GlowColorProperty =
            BindableProperty.Create(nameof(GlowColor), typeof(Color),
                typeof(PrimaryButtonBehavior), defaultValue: Color.FromArgb("#FF00BFFF"));

        public static readonly BindableProperty AnimationDurationProperty =
            BindableProperty.Create(nameof(AnimationDuration), typeof(uint),
                typeof(PrimaryButtonBehavior), defaultValue: (uint)150);

        public Color HoverColor
        {
            get => (Color)GetValue(HoverColorProperty);
            set => SetValue(HoverColorProperty, value);
        }

        public Color NormalColor
        {
            get => (Color)GetValue(NormalColorProperty);
            set => SetValue(NormalColorProperty, value);
        }

        public Color GlowColor
        {
            get => (Color)GetValue(GlowColorProperty);
            set => SetValue(GlowColorProperty, value);
        }

        public uint AnimationDuration
        {
            get => (uint)GetValue(AnimationDurationProperty);
            set => SetValue(AnimationDurationProperty, value);
        }

        // ── State ─────────────────────────────────────────────────────────

        private Button? _button;
        private PointerGestureRecognizer? _pointerRecognizer;
        private bool _isHovering;
        private bool _isPressed;

        // ── Lifecycle ─────────────────────────────────────────────────────

        protected override void OnAttachedTo(Button button)
        {
            base.OnAttachedTo(button);
            _button = button;

            // ── Press / release (all platforms) ───────────────────────────
            button.Pressed += OnPressed;
            button.Released += OnReleased;

            // ── Pointer hover (Windows + Mac Catalyst + iPadOS only) ──────
            // PointerGestureRecognizer is the correct MAUI API —
            // Button does NOT expose PointerEntered/PointerExited directly.
            _pointerRecognizer = new PointerGestureRecognizer();
            _pointerRecognizer.PointerEntered += OnPointerEntered;
            _pointerRecognizer.PointerExited += OnPointerExited;
            button.GestureRecognizers.Add(_pointerRecognizer);
        }

        protected override void OnDetachingFrom(Button button)
        {
            base.OnDetachingFrom(button);

            button.Pressed -= OnPressed;
            button.Released -= OnReleased;

            if (_pointerRecognizer is not null)
            {
                _pointerRecognizer.PointerEntered -= OnPointerEntered;
                _pointerRecognizer.PointerExited -= OnPointerExited;
                button.GestureRecognizers.Remove(_pointerRecognizer);
                _pointerRecognizer = null;
            }

            _button = null;
        }

        // ── Pointer events ────────────────────────────────────────────────

        private void OnPointerEntered(object? sender, PointerEventArgs e)
        {
            if (_button is null || !_button.IsEnabled) return;
            _isHovering = true;
            AnimateToHover();
        }

        private void OnPointerExited(object? sender, PointerEventArgs e)
        {
            if (_button is null) return;
            _isHovering = false;
            if (!_isPressed)
                AnimateToNormal();
        }

        // ── Press events ──────────────────────────────────────────────────

        private void OnPressed(object? sender, EventArgs e)
        {
            if (_button is null || !_button.IsEnabled) return;
            _isPressed = true;
            _button.CancelAnimations();
            _button.ScaleTo(0.97, 80, Easing.CubicOut);
        }

        private void OnReleased(object? sender, EventArgs e)
        {
            if (_button is null) return;
            _isPressed = false;
            _button.ScaleTo(1.0, 100, Easing.SpringOut);

            // Restore correct color based on whether pointer is still hovering
            if (_isHovering)
                AnimateToHover();
            else
                AnimateToNormal();
        }

        // ── Animation helpers ─────────────────────────────────────────────

        private void AnimateToHover()
        {
            if (_button is null) return;
            AnimateBackgroundColor(_button, HoverColor, AnimationDuration);
            AnimateGlow(_button, targetRadius: 14f, targetOpacity: 0.7f, AnimationDuration);
        }

        private void AnimateToNormal()
        {
            if (_button is null) return;
            AnimateBackgroundColor(_button, NormalColor, AnimationDuration);
            AnimateGlow(_button, targetRadius: 0f, targetOpacity: 0f, AnimationDuration);
        }

        private static void AnimateBackgroundColor(Button button, Color to, uint duration)
        {
            var from = button.BackgroundColor ?? Colors.Transparent;
            button.CancelAnimations();

            new Animation(t => button.BackgroundColor = new Color(
                    (float)(from.Red + (to.Red - from.Red) * t),
                    (float)(from.Green + (to.Green - from.Green) * t),
                    (float)(from.Blue + (to.Blue - from.Blue) * t),
                    (float)(from.Alpha + (to.Alpha - from.Alpha) * t)),
                start: 0, end: 1, easing: Easing.CubicOut)
            .Commit(button, "BgColorAnim", length: duration);
        }

        private static void AnimateGlow(Button button, float targetRadius,
                                        float targetOpacity, uint duration)
        {
            if (button.Shadow is not Shadow shadow) return;

            float fromRadius = (float)shadow.Radius;
            float fromOpacity = shadow.Opacity;

            new Animation(t =>
            {
                shadow.Radius = fromRadius + (targetRadius - fromRadius) * (float)t;
                shadow.Opacity = fromOpacity + (targetOpacity - fromOpacity) * (float)t;
            }, start: 0, end: 1, easing: Easing.CubicOut)
            .Commit(button, "GlowAnim", length: duration);
        }
    }

}

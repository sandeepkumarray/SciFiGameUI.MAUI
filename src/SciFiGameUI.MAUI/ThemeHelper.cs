// =============================================================
// ThemeHelper.cs
// =============================================================
// Runtime utility for toggling Light / Dark theme in .NET MAUI.
//
// Usage:
//   ThemeHelper.SetTheme(AppTheme.Dark);
//   ThemeHelper.Toggle();
//   bool isDark = ThemeHelper.IsDark;
// =============================================================

using Microsoft.Maui.ApplicationModel;

namespace SciFiGameUI.MAUI;

public static class ThemeHelper
{
    /// <summary>
    /// Returns true when the active theme is Dark.
    /// </summary>
    public static bool IsDark =>
        Application.Current?.RequestedTheme == AppTheme.Dark
        || (Application.Current?.UserAppTheme == AppTheme.Unspecified
            && Application.Current?.RequestedTheme == AppTheme.Dark);

    /// <summary>
    /// Explicitly set the application theme.
    /// Pass <see cref="AppTheme.Unspecified"/> to follow the OS setting.
    /// </summary>
    public static void SetTheme(AppTheme theme)
    {
        if (Application.Current is null) return;
        Application.Current.UserAppTheme = theme;
    }

    /// <summary>
    /// Toggle between Light and Dark. If the current theme is Unspecified,
    /// it evaluates the current OS theme before toggling.
    /// </summary>
    public static void Toggle()
    {
        var current = Application.Current?.UserAppTheme ?? AppTheme.Unspecified;

        if (current == AppTheme.Unspecified)
            current = Application.Current?.RequestedTheme ?? AppTheme.Light;

        SetTheme(current == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark);
    }

    /// <summary>
    /// Returns the icon source name for a light/dark toggle button.
    /// Assumes your project has "icon_sun.png" and "icon_moon.png" in Resources/Images.
    /// </summary>
    public static string ToggleIconSource =>
        IsDark ? "icon_sun.png" : "icon_moon.png";
}

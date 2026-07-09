using CommunityToolkit.Maui.Core.Extensions;
using Microsoft.Maui.Graphics.Converters;
using System.Windows;
namespace SciFiGameUI.MAUI.Services;

public class ThemeService : IThemeService
{
    public Color CurrentAccentColor { get; private set; } =
        (Color)new ColorTypeConverter().ConvertFromString("#00BFFF");

    private static readonly List<AccentPreset> _presets =
    [
        new("Cyan (Default)", Color.FromRgb(0,191,255),  Color.FromRgb(0,128,170),   Color.FromRgba(0,191,255, 102)),
        new("Neon Green",     Color.FromRgb(0,255,136),  Color.FromRgb(0,170,90),    Color.FromRgba(0,255,136, 102)),
        new("Magenta",        Color.FromRgb(255,0,200),  Color.FromRgb(170,0,140),   Color.FromRgba(255,0,200, 102)),
        new("Gold",           Color.FromRgb(255,215,0),  Color.FromRgb(180,140,0),   Color.FromRgba(255,215,0, 102)),
        new("Orange",         Color.FromRgb(255,140,0),  Color.FromRgb(180,90,0),    Color.FromRgba(255,140,0, 102)),
        new("Violet",         Color.FromRgb(160,32,240), Color.FromRgb(100,0,180),   Color.FromRgba(160,32,240, 102)),
        new("Red Alert",      Color.FromRgb(255,51,85),  Color.FromRgb(180,20,50),   Color.FromRgba(255,51,85, 102)),
        new("White",          Color.FromRgb(220,235,255),Color.FromRgb(150,170,200), Color.FromRgba(220,235,255, 102)),
    ];

    public IEnumerable<AccentPreset> GetPresets() => _presets;

    public void ApplyAccentColor(Color color)
    {
        CurrentAccentColor = color;
        var dark = Color.FromRgb((byte)(color.GetByteRed() * 0.6), (byte)(color.GetByteGreen() * 0.6), (byte)(color.GetByteBlue() * 0.6));
        var glow = Color.FromRgba(color.Red, color.Green, color.Blue, 102);
        var dict = Application.Current.Resources;
        dict["AccentColor"] = color;
        dict["AccentDarkColor"] = dark;
        dict["AccentGlowColor"] = glow;
        dict["TextAccentColor"] = color;
        dict["BorderColor"] = Color.FromRgba(color.Red, color.Green, color.Blue, 68);
        dict["BorderBrightColor"] = Color.FromRgba(color.Red, color.Green, color.Blue, 153);
        dict["AccentColor"] = color;
        dict["AccentDarkColor"] = dark;
        dict["TextAccentColor"] = color;
        dict["BorderColor"] = Color.FromRgba(color.Red, color.Green, color.Blue, 68f / 255f);
        dict["BorderBrightColor"] = Color.FromRgba(color.Red, color.Green, color.Blue, 153);
    }
}
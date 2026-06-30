namespace SciFiGameUI.MAUI.Services;

public interface IThemeService
{
    Color CurrentAccentColor { get; }
    void ApplyAccentColor(Color color);
    IEnumerable<AccentPreset> GetPresets();
}
public record AccentPreset(string Name, Color AccentColor, Color AccentDarkColor, Color GlowColor);
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics.Converters;
using SciFiGameUI.MAUI.Services;
using System.Collections.ObjectModel;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly IThemeService _theme;
    [ObservableProperty] private ObservableCollection<AccentPreset> _accentPresets;
    [ObservableProperty] private AccentPreset? _selectedPreset;
    [ObservableProperty] private string _customHex = "#00BFFF";
    [ObservableProperty] private string _statusMessage = string.Empty;
    public SettingsViewModel(IThemeService t)
    {
        _theme = t; _accentPresets = new(t.GetPresets()); _selectedPreset = _accentPresets.FirstOrDefault();
    }
    [RelayCommand]
    private void ApplyPreset(AccentPreset? p)
    {
        if (p == null) return; SelectedPreset = p; _theme.ApplyAccentColor(p.AccentColor);
        StatusMessage = $"ACCENT APPLIED: {p.Name.ToUpper()}";
    }
    [RelayCommand]
    private void ApplyCustomHex()
    {
        try { _theme.ApplyAccentColor((Color)new ColorTypeConverter().ConvertFromString(CustomHex)); StatusMessage = $"CUSTOM: {CustomHex.ToUpper()}"; }
        catch { StatusMessage = "INVALID HEX VALUE"; }
    }
}
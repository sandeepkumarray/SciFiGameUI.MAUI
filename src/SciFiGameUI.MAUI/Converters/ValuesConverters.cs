using SciFiGameUI.MAUI.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SciFiGameUI.MAUI.Converters
{
    public class GoldFormatConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is long g ? $"◈ {g:N0}" : "◈ 0";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class InvertBoolConverter : IValueConverter
    {
        public object? Convert(object? v, Type t, object? p, CultureInfo c) => v is bool b ? !b : v;
        public object? ConvertBack(object? v, Type t, object? p, CultureInfo c) => v is bool b ? !b : v;
    }

    /// <summary>true when int == 0 (show empty state).</summary>
    public class IntToBoolConverter : IValueConverter
    {
        public object Convert(object? v, Type t, object? p, CultureInfo c) => v is int n && n == 0;
        public object ConvertBack(object? v, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
    }

    public class TierToBrushConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is SkillTier st ? st switch
            {
                SkillTier.Legendary => Color.FromRgb(255, 140, 0),
                SkillTier.Elite => Color.FromRgb(160, 60, 220),
                SkillTier.Advanced => Color.FromRgb(0, 120, 255),
                _ => Color.FromRgb(100, 160, 100),
            } : (object)Colors.Gray;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class RarityToBrushConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is ItemRarity r ? r switch
            {
                ItemRarity.Legendary => Color.FromRgb(255, 140, 0),
                ItemRarity.Epic => Color.FromRgb(160, 60, 220),
                ItemRarity.Rare => Color.FromRgb(0, 120, 255),
                ItemRarity.Uncommon => Color.FromRgb(0, 200, 100),
                _ => Color.FromRgb(160, 160, 160),
            } : (object)Colors.Gray;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class BoolToOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => (value is bool b && b) ? 1.0 : 0.3;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

}

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Graphics.Text;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Models
{
    public partial class MarketCategory : ObservableObject
    {
        public string Key { get; set; } = "";
        public string Name { get; set; } = "";

        [ObservableProperty] private bool isSelected;
        [ObservableProperty] private Color backgroundColor = Color.FromArgb("#14000A14");
        [ObservableProperty] private Color textColor = Colors.White;

        public MarketCategory() { }

        public MarketCategory(string key, string name, bool selected = false)
        {
            Key = key;
            Name = name;
            IsSelected = selected;
            RefreshVisual();
        }

        partial void OnIsSelectedChanged(bool value) => RefreshVisual();

        private void RefreshVisual()
        {
            BackgroundColor = IsSelected
                ? Color.FromArgb("#2200BFFF")
                : Color.FromArgb("#14000A14");

            TextColor = IsSelected
                ? Color.FromArgb("#7FDBFF")
                : Colors.White;
        }
    }

    public class MarketBundle
    {
        public string Name { get; set; } = "";
        public string Tag { get; set; } = "";
        public string Description { get; set; } = "";
        public int Price { get; set; }
        public int OriginalPrice { get; set; }
        public int DiscountPercent => OriginalPrice > Price
            ? (int)Math.Round((OriginalPrice - Price) * 100d / OriginalPrice)
            : 0;

        public string PriceText => $"{Price:N0} CR";
        public string OriginalPriceText => $"{OriginalPrice:N0} CR";
        public List<string> Rewards { get; set; } = [];
        public DateTime EndsAtUtc { get; set; } = DateTime.UtcNow.AddHours(8);

        public string RemainingText
        {
            get
            {
                var left = EndsAtUtc - DateTime.UtcNow;
                if (left <= TimeSpan.Zero) return "ENDED";
                if (left.TotalDays >= 1) return $"{(int)left.TotalDays}D {left.Hours}H LEFT";
                return $"{left.Hours:D2}:{left.Minutes:D2}:{left.Seconds:D2}";
            }
        }
    }

    public class MarketItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string CategoryKey { get; set; } = "";
        public string Name { get; set; } = "";
        public string TypeLabel { get; set; } = "";
        public string Rarity { get; set; } = "COMMON";
        public string IconGlyph { get; set; } = "✦";
        public int Price { get; set; }
        public int? OriginalPrice { get; set; }
        public string Description { get; set; } = "";
        public List<string> Stats { get; set; } = [];
        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }

        public string PriceText => $"{Price:N0} CR";
        public string OriginalPriceText => OriginalPrice.HasValue ? $"{OriginalPrice.Value:N0} CR" : "";
        public bool HasDiscount => OriginalPrice.HasValue && OriginalPrice.Value > Price;

        public int DiscountPercent => HasDiscount
            ? (int)Math.Round((OriginalPrice!.Value - Price) * 100d / OriginalPrice.Value)
            : 0;

        public Color RarityBackground =>
            Rarity switch
            {
                "LEGENDARY" => Color.FromArgb("#22FFB000"),
                "EPIC" => Color.FromArgb("#227C4DFF"),
                "RARE" => Color.FromArgb("#2200BFFF"),
                "UNCOMMON" => Color.FromArgb("#2244AA44"),
                _ => Color.FromArgb("#22999999")
            };

        public Color RarityStroke =>
            Rarity switch
            {
                "LEGENDARY" => Color.FromArgb("#FFB000"),
                "EPIC" => Color.FromArgb("#7C4DFF"),
                "RARE" => Color.FromArgb("#00BFFF"),
                "UNCOMMON" => Color.FromArgb("#44CC66"),
                _ => Color.FromArgb("#888888")
            };

        public Color RarityTextColor =>
            Rarity switch
            {
                "LEGENDARY" => Color.FromArgb("#FFE2A8"),
                "EPIC" => Color.FromArgb("#D2C1FF"),
                "RARE" => Color.FromArgb("#7FDBFF"),
                "UNCOMMON" => Color.FromArgb("#B8F3B3"),
                _ => Color.FromArgb("#E0E0E0")
            };
    }
}

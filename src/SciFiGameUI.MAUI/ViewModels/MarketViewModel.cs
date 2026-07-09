using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SciFiGameUI.MAUI.ViewModels
{
    public partial class MarketViewModel : ObservableObject
    {
        public ObservableCollection<MarketCategory> Categories { get; } = [];
        public ObservableCollection<MarketBundle> FeaturedBundles { get; } = [];
        public ObservableCollection<MarketItem> AllItems { get; } = [];
        public ObservableCollection<MarketItem> VisibleItems { get; } = [];

        private readonly IDispatcherTimer _timer;

        [ObservableProperty] private string searchText = string.Empty;
        [ObservableProperty] private int credits = 128450;
        [ObservableProperty] private MarketCategory? selectedCategory;
        [ObservableProperty] private bool showDiscountOnly;
        [ObservableProperty] private bool showFeaturedOnly;
        [ObservableProperty] private string statusMessage = "MARKET ONLINE";

        public string SelectedCategoryTitle => SelectedCategory?.Name?.ToUpperInvariant() ?? "ALL STOCK";
        public string FilterSummary => $"{VisibleItems.Count} RESULTS";

        public MarketViewModel()
        {
            Seed();

            SelectedCategory = Categories.FirstOrDefault();
            RefreshItems();

            _timer = Application.Current!.Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, _) =>
            {
                OnPropertyChanged(nameof(FeaturedBundles));
            };
            _timer.Start();
        }

        partial void OnSearchTextChanged(string value) => RefreshItems();
        partial void OnShowDiscountOnlyChanged(bool value) => RefreshItems();
        partial void OnShowFeaturedOnlyChanged(bool value) => RefreshItems();

        partial void OnSelectedCategoryChanged(MarketCategory? value)
        {
            OnPropertyChanged(nameof(SelectedCategoryTitle));
            RefreshItems();
        }

        [RelayCommand]
        private void SelectCategory(MarketCategory category)
        {
            foreach (var item in Categories)
                item.IsSelected = false;

            category.IsSelected = true;
            SelectedCategory = category;
        }

        [RelayCommand]
        private void ToggleDiscountOnly() => ShowDiscountOnly = !ShowDiscountOnly;

        [RelayCommand]
        private void ToggleFeaturedOnly() => ShowFeaturedOnly = !ShowFeaturedOnly;

        [RelayCommand]
        private async Task BuyBundle(MarketBundle bundle)
        {
            if (Credits < bundle.Price)
            {
                StatusMessage = "INSUFFICIENT CREDITS";
                await Shell.Current.DisplayAlert("Purchase Failed", "Not enough credits.", "OK");
                return;
            }

            Credits -= bundle.Price;
            StatusMessage = $"{bundle.Name.ToUpperInvariant()} ACQUIRED";
            await Shell.Current.DisplayAlert("Bundle Purchased", $"{bundle.Name} acquired.", "OK");
        }

        [RelayCommand]
        private async Task BuyItem(MarketItem item)
        {
            if (Credits < item.Price)
            {
                StatusMessage = "INSUFFICIENT CREDITS";
                await Shell.Current.DisplayAlert("Purchase Failed", "Not enough credits.", "OK");
                return;
            }

            Credits -= item.Price;
            StatusMessage = $"{item.Name.ToUpperInvariant()} ADDED TO INVENTORY";
            await Shell.Current.DisplayAlert("Purchase Complete", $"{item.Name} added to inventory.", "OK");
        }

        public void Cleanup()
        {
            _timer?.Stop();
        }

        private void RefreshItems()
        {
            VisibleItems.Clear();

            var query = AllItems.AsEnumerable();

            if (SelectedCategory is not null && SelectedCategory.Key != "all")
                query = query.Where(x => x.CategoryKey == SelectedCategory.Key);

            if (ShowDiscountOnly)
                query = query.Where(x => x.HasDiscount);

            if (ShowFeaturedOnly)
                query = query.Where(x => x.IsFeatured);

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var term = SearchText.Trim().ToLowerInvariant();
                query = query.Where(x =>
                    x.Name.ToLowerInvariant().Contains(term) ||
                    x.Description.ToLowerInvariant().Contains(term) ||
                    x.TypeLabel.ToLowerInvariant().Contains(term) ||
                    x.Rarity.ToLowerInvariant().Contains(term));
            }

            foreach (var item in query)
                VisibleItems.Add(item);

            OnPropertyChanged(nameof(FilterSummary));
        }

        private void Seed()
        {
            Categories.Add(new MarketCategory("all", "All", true));
            Categories.Add(new MarketCategory("bundles", "Bundles"));
            Categories.Add(new MarketCategory("skills", "Skills"));
            Categories.Add(new MarketCategory("weapons", "Weapons"));
            Categories.Add(new MarketCategory("armor", "Armor"));
            Categories.Add(new MarketCategory("boots", "Boots"));
            Categories.Add(new MarketCategory("utility", "Utility"));

            FeaturedBundles.Add(new MarketBundle
            {
                Name = "Vanguard Starter Pack",
                Tag = "BEST VALUE",
                Description = "Combat-ready starter bundle with premium credits, a rare rifle, med-gel, and booster shards.",
                Price = 2400,
                OriginalPrice = 3200,
                EndsAtUtc = DateTime.UtcNow.AddHours(12),
                Rewards = ["+25,000 Credits", "+1 Rare Pulse Rifle", "+5 Med-Gel", "+2 Booster Shards"]
            });

            FeaturedBundles.Add(new MarketBundle
            {
                Name = "Operative Skill Cache",
                Tag = "LIMITED",
                Description = "Unlock tactical progression with skill tokens, upgrade cores, and a random epic module.",
                Price = 3200,
                OriginalPrice = 4100,
                EndsAtUtc = DateTime.UtcNow.AddHours(7),
                Rewards = ["+8 Skill Tokens", "+3 Upgrade Cores", "+1 Epic Skill Module"]
            });

            AllItems.Add(new MarketItem
            {
                CategoryKey = "weapons",
                Name = "VX Pulse Rifle",
                TypeLabel = "Weapon",
                Rarity = "RARE",
                IconGlyph = "⌁",
                Price = 5200,
                OriginalPrice = 6100,
                IsFeatured = true,
                Description = "Mid-range plasma rifle with stable recoil and armor shred.",
                Stats = ["DMG +42", "CRIT +8%", "PEN +12"]
            });

            AllItems.Add(new MarketItem
            {
                CategoryKey = "armor",
                Name = "Aegis Frame",
                TypeLabel = "Armor",
                Rarity = "EPIC",
                IconGlyph = "⛨",
                Price = 6800,
                IsFeatured = true,
                Description = "Heavy torso plating tuned for kinetic absorption.",
                Stats = ["DEF +55", "RES +18", "HP +120"]
            });

            AllItems.Add(new MarketItem
            {
                CategoryKey = "boots",
                Name = "Phase Boots",
                TypeLabel = "Boots",
                Rarity = "UNCOMMON",
                IconGlyph = "⟫",
                Price = 2600,
                OriginalPrice = 3100,
                Description = "Mobility boots with blink-assisted acceleration.",
                Stats = ["SPD +14", "EVA +6%", "NOISE -10%"]
            });

            AllItems.Add(new MarketItem
            {
                CategoryKey = "skills",
                Name = "Overload Shot",
                TypeLabel = "Skill",
                Rarity = "RARE",
                IconGlyph = "✦",
                Price = 4100,
                Description = "Charge a high-voltage shot that bursts through shields.",
                Stats = ["Power 82", "Cooldown 9s", "Shock +18"]
            });

            AllItems.Add(new MarketItem
            {
                CategoryKey = "skills",
                Name = "Ghost Protocol",
                TypeLabel = "Skill",
                Rarity = "EPIC",
                IconGlyph = "◈",
                Price = 5900,
                OriginalPrice = 7000,
                IsNew = true,
                Description = "Temporary stealth enhancement with movement bonus.",
                Stats = ["Stealth +30", "Speed +12", "Duration 8s"]
            });

            AllItems.Add(new MarketItem
            {
                CategoryKey = "utility",
                Name = "Nano Med Injector",
                TypeLabel = "Utility",
                Rarity = "COMMON",
                IconGlyph = "✚",
                Price = 900,
                Description = "Instant field recovery injector for sustained missions.",
                Stats = ["Heal +75", "Use Time 1.2s"]
            });
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SciFiGameUI.MAUI.ViewModels
{
    public partial class CharacterViewModel : ObservableObject
    {
        public ObservableCollection<EquipmentSlot> LeftSlots { get; } = [];
        public ObservableCollection<EquipmentSlot> RightSlots { get; } = [];

        [ObservableProperty] private CharacterAppearance character = new();
        [ObservableProperty]
        private MarketFeaturedItem featuredItem = new()
        {
            Name = "BREWING XP POTION",
            Description = "Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium.",
            IconSource = "potion_xp.png"
        };

        [ObservableProperty] private int gemCount = 3450;
        [ObservableProperty] private int goldCount = 345000;
        [ObservableProperty] private bool isStatsExpanded;

        public CharacterViewModel()
        {
            LeftSlots.Add(new EquipmentSlot { SlotKey = "head", SlotName = "Head", IconSource = "icon_head.png", IsEquipped = true });
            LeftSlots.Add(new EquipmentSlot { SlotKey = "chest", SlotName = "Chest", IconSource = "icon_chest.png", IsEquipped = true });
            LeftSlots.Add(new EquipmentSlot { SlotKey = "legs", SlotName = "Legs", IconSource = "icon_legs.png", IsEquipped = true });
            LeftSlots.Add(new EquipmentSlot { SlotKey = "wand", SlotName = "Wand", IconSource = "icon_wand.png", IsEquipped = true });

            RightSlots.Add(new EquipmentSlot { SlotKey = "book", SlotName = "Book", IconSource = "icon_book.png", IsEquipped = true });
            RightSlots.Add(new EquipmentSlot { SlotKey = "amulet", SlotName = "Amulet", IconSource = "icon_amulet.png", IsEquipped = true });
            RightSlots.Add(new EquipmentSlot { SlotKey = "ring1", SlotName = "Ring", IconSource = "icon_ring1.png", IsEquipped = true });
            RightSlots.Add(new EquipmentSlot { SlotKey = "ring2", SlotName = "Ring", IconSource = "icon_ring2.png", IsEquipped = true });

            ApplyEquippedVisuals();
        }

        [RelayCommand]
        private void GoBack() => Shell.Current.GoToAsync("..");

        [RelayCommand]
        private void ToggleStats() => IsStatsExpanded = !IsStatsExpanded;

        [RelayCommand]
        private async Task OpenSlot(EquipmentSlot slot)
        {
            // Navigate to inventory picker filtered by slot.SlotKey
            await Shell.Current.DisplayAlert("Slot", $"Open picker for {slot.SlotName}", "OK");
        }

        public void EquipItem(string slotKey, string itemId, string overlayImage)
        {
            var slot = LeftSlots.Concat(RightSlots).FirstOrDefault(s => s.SlotKey == slotKey);
            if (slot is null) return;

            slot.IsEquipped = true;
            slot.EquippedItemId = itemId;

            switch (slotKey)
            {
                case "head": Character.HeadImage = overlayImage; Character.HasHead = true; break;
                case "chest": Character.ChestImage = overlayImage; Character.HasChest = true; break;
                case "legs": Character.LegsImage = overlayImage; Character.HasLegs = true; break;
                case "wand": Character.WandImage = overlayImage; Character.HasWand = true; break;
                case "amulet": Character.AmuletImage = overlayImage; Character.HasAmulet = true; break;
                case "ring1":
                case "ring2":
                    Character.RingGlowImage = overlayImage;
                    Character.HasAnyRing = true;
                    break;
            }
        }

        public void UnequipItem(string slotKey)
        {
            var slot = LeftSlots.Concat(RightSlots).FirstOrDefault(s => s.SlotKey == slotKey);
            if (slot is null) return;

            slot.IsEquipped = false;
            slot.EquippedItemId = null;

            switch (slotKey)
            {
                case "head": Character.HasHead = false; break;
                case "chest": Character.HasChest = false; break;
                case "legs": Character.HasLegs = false; break;
                case "wand": Character.HasWand = false; break;
                case "amulet": Character.HasAmulet = false; break;
            }
        }

        private void ApplyEquippedVisuals()
        {
            Character.HeadImage = "layer_head_default.png";
            Character.HasHead = true;

            Character.ChestImage = "layer_chest_default.png";
            Character.HasChest = true;

            Character.LegsImage = "layer_legs_default.png";
            Character.HasLegs = true;

            Character.WandImage = "layer_wand_default.png";
            Character.HasWand = true;

            Character.AmuletImage = "layer_amulet_default.png";
            Character.HasAmulet = true;

            Character.RingGlowImage = "layer_ring_glow.png";
            Character.HasAnyRing = true;
        }
    }
}

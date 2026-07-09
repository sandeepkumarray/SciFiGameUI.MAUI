using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Models
{
    public partial class EquipmentSlot : ObservableObject
    {
        public string SlotKey { get; set; } = "";
        public string SlotName { get; set; } = "";

        [ObservableProperty] private string iconSource = "slot_empty.png";
        [ObservableProperty] private bool isEquipped;
        [ObservableProperty] private string? equippedItemId;
    }

    public partial class CharacterAppearance : ObservableObject
    {
        [ObservableProperty] private string baseBodyImage = "char_base.png";

        [ObservableProperty] private string? headImage;
        [ObservableProperty] private bool hasHead;

        [ObservableProperty] private string? chestImage;
        [ObservableProperty] private bool hasChest;

        [ObservableProperty] private string? legsImage;
        [ObservableProperty] private bool hasLegs;

        [ObservableProperty] private string? wandImage;
        [ObservableProperty] private bool hasWand;

        [ObservableProperty] private string? amuletImage;
        [ObservableProperty] private bool hasAmulet;

        [ObservableProperty] private string? ringGlowImage;
        [ObservableProperty] private bool hasAnyRing;
    }

    public class MarketFeaturedItem
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string IconSource { get; set; } = "";
    }
}

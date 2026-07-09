using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Models
{

    public class InventoryItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ItemType Type { get; set; }
        public ItemRarity Rarity { get; set; }
        public int Level { get; set; } = 1;
        public int MaxLevel { get; set; } = 10;
        public int Quantity { get; set; } = 1;
        public int Value { get; set; } = 50;
        public long BasePrice { get; set; } = 100;
        public long SellPrice => (long)(BasePrice * 0.6);
        public bool IsEquipped { get; set; }
        public string IconGlyph { get; set; } = "■";
        public int UpgradeCostGold { get; set; } = 500; 
        public bool IsStackable { get; set; }
        public List<ItemStat> Stats { get; set; } = new();
    }

    public class ItemStat { public string Name { get; set; } = ""; public string Value { get; set; } = ""; }

    public class MarketListing
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public InventoryItem Item { get; set; } = new();
        public long Price { get; set; }
        public string Seller { get; set; } = string.Empty;
    }
}

using System.Collections.Generic;

namespace SciFiGameUI.MAUI.Models;

public sealed class ItemDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ItemType Type { get; set; }
    public EquipmentSlotType Slot { get; set; }
    public ItemRarity Rarity { get; set; }
    public string IconGlyph { get; set; } = "◈";
    public int MinLevel { get; set; } = 1;
    public int MaxLevel { get; set; } = 100;
    public int BaseBuyPrice { get; set; }
    public int BaseSellPrice { get; set; }
    public List<ItemStatDefinition> BaseStats { get; set; } = new();
    public List<ItemModifier> AllowedModifiers { get; set; } = new();
    public string ScalingProfileId { get; set; } = "default";
    public bool IsTradable { get; set; } = true;
    public bool IsAdminOnly { get; set; }
}

using System;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public sealed class ItemScalingService : IItemScalingService
{
    public ComputedItemStats Compute(ItemDefinition def, ItemInstance item)
    {
        var rarityMultiplier = def.Rarity switch
        {
            ItemRarity.Common => 1.00m,
            ItemRarity.Rare => 1.15m,
            ItemRarity.Epic => 1.35m,
            ItemRarity.Legendary => 1.65m,
            _ => 1.00m
        };

        var levelFactor = 1m + ((item.Level - 1) * 0.08m);
        var enhanceFactor = 1m + (item.EnhancementRank * 0.05m);
        var result = new ComputedItemStats();

        foreach (var stat in def.BaseStats)
        {
            var scaled = stat.BaseValue * levelFactor * rarityMultiplier * enhanceFactor;
            result.Values[stat.StatType] = (int)Math.Round(scaled);
        }

        foreach (var bonus in item.BonusStats)
            result.Values[bonus.StatType] = result.Values.GetValueOrDefault(bonus.StatType) + bonus.Value;

        return result;
    }

    public int GetUpgradeCost(ItemDefinition def, ItemInstance item)
        => (int)Math.Round(def.BaseBuyPrice * (1 + item.Level * 0.45m + item.EnhancementRank * 0.75m));

    public int GetSellValue(ItemDefinition def, ItemInstance item)
        => (int)Math.Round(GetUpgradeCost(def, item) * 0.60m);
}

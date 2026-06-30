using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public interface IItemScalingService
{
    ComputedItemStats Compute(ItemDefinition definition, ItemInstance instance);
    int GetUpgradeCost(ItemDefinition definition, ItemInstance instance);
    int GetSellValue(ItemDefinition definition, ItemInstance instance);
}

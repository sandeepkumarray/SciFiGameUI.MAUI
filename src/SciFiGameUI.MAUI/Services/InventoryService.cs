using SciFiGameUI.MAUI.Models;
using System.Runtime.Intrinsics.Arm;
namespace SciFiGameUI.MAUI.Services;

public class InventoryService(IPlayerDataService pd, ISaveGameService save, IPlayerService player, IItemScalingService scaling) : IInventoryService
{
    public IReadOnlyList<ItemInstance> Items => save.Current.Inventory;

    public IEnumerable<InventoryItem> GetItems() => pd.GetCurrentPlayer().Inventory;
    public bool UpgradeItem(string id, long gold, out string error)
    {
        var item = pd.GetCurrentPlayer().Inventory.FirstOrDefault(i => i.Id == id);
        if (item == null) { error = "Item not found."; return false; }
        if (item.Level >= item.MaxLevel) { error = "Already at max level."; return false; }
        if (gold < item.UpgradeCostGold) { error = "Insufficient Gold."; return false; }
        item.Level++;
        pd.GetCurrentPlayer().Gold -= item.UpgradeCostGold;
        error = string.Empty; return true;
    }
    public bool EquipItem(string id) { var i = pd.GetCurrentPlayer().Inventory.FirstOrDefault(x => x.Id == id); if (i == null) return false; i.IsEquipped = true; return true; }
    public bool UnequipItem(string id) { var i = pd.GetCurrentPlayer().Inventory.FirstOrDefault(x => x.Id == id); if (i == null) return false; i.IsEquipped = false; return true; }


    public void Add(ItemInstance item) => save.Current.Inventory.Add(item);

    public void Remove(ItemInstance item) => save.Current.Inventory.Remove(item);

    public bool Upgrade(ItemDefinition definition, ItemInstance instance)
    {
        var cost = scaling.GetUpgradeCost(definition, instance);
        if (!player.SpendGold(cost) || instance.Level >= definition.MaxLevel) return false;
        instance.Level++;
        return true;
    }

    public void Equip(ItemInstance instance)
    {
        foreach (var item in save.Current.Inventory.Where(i => i.DefinitionId == instance.DefinitionId))
            item.IsEquipped = false;
        instance.IsEquipped = true;
    }

}
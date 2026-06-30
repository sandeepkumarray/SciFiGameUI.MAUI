using SciFiGameUI.MAUI.Models;
namespace SciFiGameUI.MAUI.Services;

public interface IInventoryService
{
    IEnumerable<InventoryItem> GetItems();
    bool UpgradeItem(string id, long gold, out string error);
    bool EquipItem(string id);
    bool UnequipItem(string id); 
    IReadOnlyList<ItemInstance> Items { get; }
    void Add(ItemInstance item);
    void Remove(ItemInstance item);
    bool Upgrade(ItemDefinition definition, ItemInstance instance);
    void Equip(ItemInstance instance);

}
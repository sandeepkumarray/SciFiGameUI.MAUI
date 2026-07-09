using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Repositories;

namespace SciFiGameUI.MAUI.Services;

public sealed class AdminItemService : IAdminItemService
{
    private readonly IItemRepository _repo;

    public AdminItemService(IItemRepository repo) => _repo = repo;

    public Task<List<ItemDefinition>> LoadAllAsync() => _repo.LoadAllAsync();

    public Task SaveAllAsync(List<ItemDefinition> items) => _repo.SaveAllAsync(items);

    public ItemDefinition CreateNewDefinition() => new()
    {
        Id = $"item-{Guid.NewGuid():N}"[..13],
        Name = "New Item",
        Description = "Describe the item.",
        Type = ItemType.Weapon,
        Slot = EquipmentSlotType.Weapon,
        Rarity = ItemRarity.Common,
        BaseBuyPrice = 100,
        BaseSellPrice = 60,
        BaseStats = new List<ItemStatDefinition> { new() { StatType = StatType.Strength, BaseValue = 5 } }
    };
}

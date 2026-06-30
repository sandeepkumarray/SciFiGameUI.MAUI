using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Repositories;
using SciFiGameUI.MAUI.Services;

namespace SciFiGameUI.MAUI.ViewModels;

public sealed class ItemDetailsViewModel : ViewModelBase
{
    private readonly IItemRepository _itemRepo;
    private readonly IItemScalingService _scaling;
    private ItemInstance? _selectedItem;
    private ItemDefinition? _definition;
    private ComputedItemStats? _computed;
    private ComputedItemStats? _nextLevelPreview;
    private int _upgradeCost;
    private int _sellValue;

    public ItemInstance? SelectedItem { get => _selectedItem; set => SetProperty(ref _selectedItem, value); }
    public ItemDefinition? Definition { get => _definition; set => SetProperty(ref _definition, value); }
    public ComputedItemStats? Computed { get => _computed; set => SetProperty(ref _computed, value); }
    public ComputedItemStats? NextLevelPreview { get => _nextLevelPreview; set => SetProperty(ref _nextLevelPreview, value); }
    public int UpgradeCost { get => _upgradeCost; set => SetProperty(ref _upgradeCost, value); }
    public int SellValue { get => _sellValue; set => SetProperty(ref _sellValue, value); }

    public ItemDetailsViewModel(IItemRepository itemRepo, IItemScalingService scaling)
    {
        _itemRepo = itemRepo;
        _scaling = scaling;
    }

    public void Load(ItemInstance instance)
    {
        SelectedItem = instance;
        Definition = _itemRepo.GetDefinition(instance.DefinitionId);
        if (Definition == null) return;
        Computed = _scaling.Compute(Definition, instance);
        var preview = new ItemInstance
        {
            InstanceId = instance.InstanceId,
            DefinitionId = instance.DefinitionId,
            Level = instance.Level < Definition.MaxLevel ? instance.Level + 1 : instance.Level,
            EnhancementRank = instance.EnhancementRank,
            Quantity = instance.Quantity,
            BonusStats = new(instance.BonusStats)
        };
        NextLevelPreview = _scaling.Compute(Definition, preview);
        UpgradeCost = _scaling.GetUpgradeCost(Definition, instance);
        SellValue = _scaling.GetSellValue(Definition, instance);
    }
}

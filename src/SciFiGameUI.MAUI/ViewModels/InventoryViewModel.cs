using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using System.Collections.ObjectModel;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class InventoryViewModel : ViewModelBase
{
    // ── Constants ─────────────────────────────────────────────────────
    public const int TotalSlots = 20;   // full grid always 100
    public const int DefaultSlots = 10;    // default unlocked slots

    // ── State ─────────────────────────────────────────────────────────

    private readonly IInventoryService _inv;
    private readonly IPlayerDataService _pd;
    [ObservableProperty] private ObservableCollection<InventoryItem> _items;
    [ObservableProperty] private InventoryItem? _selectedItem;
    [ObservableProperty] private string _filterType = "All";
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private int _unlockedSlots = DefaultSlots;
    [ObservableProperty] private int _usedSlots;
    [ObservableProperty] private int _totalValue;

    public long PlayerGold => _pd.GetCurrentPlayer().Gold;

    [ObservableProperty]
    private ObservableCollection<InventorySlot> _slots = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSlotSelected))]
    private InventorySlot? _selectedSlot;

    public bool IsItemSelected => SelectedItem is not null;
    public bool IsSlotSelected => SelectedSlot?.IsFilled == true;

    [ObservableProperty]
    private ObservableCollection<string> _categories = ["All", "Weapon", "Armor", "Implant", "Module", "Consumable", "Material", "Misc."];

    public InventoryViewModel(IInventoryService inv, IPlayerDataService pd)
    {
        _inv = inv;
        _pd = pd;
        _items = new ObservableCollection<InventoryItem>(inv.GetItems());
        BuildSlots(Items.ToList());
    }

    public IEnumerable<InventoryItem> FilteredItems => FilterType == "All"
        ? Items : Items.Where(i => i.Type.ToString() == FilterType);

    public double CapacityProgress =>
        UnlockedSlots > 0
            ? Math.Clamp((double)UsedSlots / UnlockedSlots, 0, 1)
            : 0;

    [RelayCommand]
    private void SelectItem(InventoryItem i) => SelectedItem = i;

    [RelayCommand]
    private void FilterCategory(string t)
    {
        FilterType = t; 
        OnPropertyChanged(nameof(FilteredItems));
        BuildSlots(FilteredItems.ToList());
    }

    [RelayCommand]
    private void UpgradeItem(InventoryItem? item)
    {
        if (item == null) return;
        StatusMessage = _inv.UpgradeItem(item.Id, PlayerGold, out var err)
            ? $"{item.Name} → LV.{item.Level}" : $"FAILED: {err}";
        OnPropertyChanged(nameof(PlayerGold));
    }

    [RelayCommand]
    private void EquipToggle(InventoryItem? item)
    {
        if (item == null) return;
        if (item.IsEquipped) _inv.UnequipItem(item.Id); else _inv.EquipItem(item.Id);
        OnPropertyChanged(nameof(FilteredItems));
    }

    private void BuildSlots(List<InventoryItem> items)
    {
        var newSlots = new ObservableCollection<InventorySlot>();

        for (int i = 0; i < TotalSlots; i++)
        {
            if (i < items.Count)
                newSlots.Add(InventorySlot.FromItem(i, items[i]));
            else if (i < UnlockedSlots)
                newSlots.Add(InventorySlot.CreateEmpty(i));
            else
                newSlots.Add(InventorySlot.CreateLocked(i));
        }

        Slots = newSlots;
        UsedSlots = items.Count;
        TotalValue = items.Sum(it => it.Value * it.Quantity);
        OnPropertyChanged(nameof(CapacityProgress));
    }

    [RelayCommand]
    private void DropItem(InventoryItem? item)
    {
        if (item is null) return;

        var slot = Slots.FirstOrDefault(s => s.Item == item);
        if (slot is not null)
        {
            slot.Item = null;
            slot.State = SlotState.Empty;
        }

        SelectedItem = null;
        SelectedSlot = null;
        UsedSlots = Slots.Count(s => s.IsFilled);
        TotalValue = Slots.Where(s => s.IsFilled).Sum(s => s.Item!.Value * s.Item.Quantity);
        StatusMessage = $"{item.Name} DROPPED";
        OnPropertyChanged(nameof(CapacityProgress));
    }

    [RelayCommand]
    private void UnlockSlots()
    {
        if (UnlockedSlots >= TotalSlots) return;

        int newLimit = Math.Min(UnlockedSlots + 10, TotalSlots);

        // Update locked → empty for newly unlocked range
        for (int i = UnlockedSlots; i < newLimit; i++)
        {
            var s = Slots[i];
            if (s.IsLocked)
            {
                s.State = SlotState.Empty;
            }
        }

        UnlockedSlots = newLimit;
        StatusMessage = $"STORAGE EXPANDED TO {UnlockedSlots} SLOTS";
        OnPropertyChanged(nameof(CapacityProgress));
    }
}
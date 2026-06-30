using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SciFiGameUI.MAUI.ViewModels;

public partial class AdminViewModel(IAdminItemService admin, IItemScalingService scaling) : ViewModelBase
{
    private ItemDefinition? _selectedItem;
    private int _previewLevel = 1;
    private ComputedItemStats? _previewStats;
    private string _statusMessage = string.Empty;

    public ObservableCollection<ItemDefinition> Items { get; } = new();
    public ItemDefinition? SelectedItem { get => _selectedItem; set { if (SetProperty(ref _selectedItem, value)) RefreshPreview(); } }
    public int PreviewLevel { get => _previewLevel; set { if (SetProperty(ref _previewLevel, value)) RefreshPreview(); } }
    public ComputedItemStats? PreviewStats { get => _previewStats; set => SetProperty(ref _previewStats, value); }
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

    public async Task InitializeAsync()
    {
        Items.Clear();
        foreach (var item in await admin.LoadAllAsync())
            Items.Add(item);
        SelectedItem = Items.FirstOrDefault();
    }

    [RelayCommand]
    private void NewItem()
    {
        var item = admin.CreateNewDefinition();
        Items.Add(item);
        SelectedItem = item;
        StatusMessage = "New item created.";
    }

    [RelayCommand]
    private async Task Save()
    {
        await admin.SaveAllAsync(Items.ToList());
        StatusMessage = "Item catalog saved.";
    }

    [RelayCommand]
    private void Delete()
    {
        if (SelectedItem == null) return;
        Items.Remove(SelectedItem);
        SelectedItem = Items.FirstOrDefault();
        StatusMessage = "Item removed from catalog.";
    }

    private void RefreshPreview()
    {
        if (SelectedItem == null) return;
        var instance = new ItemInstance { DefinitionId = SelectedItem.Id, Level = PreviewLevel };
        PreviewStats = scaling.Compute(SelectedItem, instance);
    }
}

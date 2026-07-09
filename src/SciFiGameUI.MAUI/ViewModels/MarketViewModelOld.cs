using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using System.Collections.ObjectModel;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class MarketViewModelOld : ViewModelBase
{
    private readonly IMarketService _mkt;
    private readonly IPlayerDataService _pd;
    private readonly IInventoryService _inv;
    [ObservableProperty] private ObservableCollection<MarketListing> _listings;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private string _activeTab = "Buy";
    public long PlayerGold => _pd.GetCurrentPlayer().Gold;
    public IEnumerable<InventoryItem> SellableItems =>
        _pd.GetCurrentPlayer().Inventory.Where(i => !i.IsEquipped);
    public MarketViewModelOld(IMarketService mkt, IPlayerDataService pd, IInventoryService inv)
    {
        _mkt = mkt; _pd = pd; _inv = inv;
        _listings = new ObservableCollection<MarketListing>(mkt.GetListings());
    }
    [RelayCommand] private void SwitchTab(string t) => ActiveTab = t;
    [RelayCommand]
    private void BuyItem(MarketListing? l)
    {
        if (l == null) return;
        if (_mkt.BuyItem(l.Id, out var err)) { Listings.Remove(l); StatusMessage = $"ACQUIRED: {l.Item.Name}"; OnPropertyChanged(nameof(PlayerGold)); }
        else StatusMessage = $"FAILED: {err}";
    }
    [RelayCommand]
    private void SellItem(InventoryItem? item)
    {
        if (item == null) return;
        if (_mkt.SellItem(item.Id, item.SellPrice, out var err)) { StatusMessage = $"SOLD: {item.Name} for ◈{item.SellPrice:N0}"; OnPropertyChanged(nameof(PlayerGold)); OnPropertyChanged(nameof(SellableItems)); }
        else StatusMessage = $"FAILED: {err}";
    }
}
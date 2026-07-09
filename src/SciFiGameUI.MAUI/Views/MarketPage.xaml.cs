using CommunityToolkit.Maui.Extensions;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.ViewModels;
using SciFiGameUI.MAUI.Views.PopUps;

namespace SciFiGameUI.MAUI.Views;

public partial class MarketPage : ContentView
{
    private MarketViewModel Vm => (MarketViewModel)BindingContext;

    public MarketPage()
    {
        InitializeComponent();
        BindingContext = new MarketViewModel();
    }

    //protected override void OnDisappearing()
    //{
    //    base.OnDisappearing();
    //    Vm.Cleanup();
    //}

    private async Task<bool> ConfirmPurchase(string name, string description, string priceText)
    {
        var popup = new BuyConfirmPopup(name, description, priceText);
        //var result = await this.ShowPopupAsync(popup);
        return true;
    }

    private async void OnBuyItemRequested(MarketItem item)
    {
        var ok = await ConfirmPurchase(item.Name, item.Description, item.PriceText);
        if (ok)
            await Vm.BuyItemCommand.ExecuteAsync(item);
    }

    private async void OnBuyBundleRequested(MarketBundle bundle)
    {
        var ok = await ConfirmPurchase(bundle.Name, bundle.Description, bundle.PriceText);
        if (ok)
            await Vm.BuyBundleCommand.ExecuteAsync(bundle);
    }
}
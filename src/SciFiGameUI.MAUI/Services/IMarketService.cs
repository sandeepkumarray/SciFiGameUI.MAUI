using SciFiGameUI.MAUI.Models;
namespace SciFiGameUI.MAUI.Services;

public interface IMarketService
{
    IEnumerable<MarketListing> GetListings();
    bool BuyItem(string id, out string error);
    bool SellItem(string id, long price, out string error);
}
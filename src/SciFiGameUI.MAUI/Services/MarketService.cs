using SciFiGameUI.MAUI.Models;
namespace SciFiGameUI.MAUI.Services;

public class MarketService(IPlayerDataService pd) : IMarketService
{
    private readonly List<MarketListing> _listings = new()
    {
        new(){ Item=new(){ Name="Arc Cannon MkII",    Type=ItemType.Weapon,  Rarity=ItemRarity.Epic,     Level=6,BasePrice=35000,IconGlyph="🔫"},Price=35000,Seller="XENOS_CORP"},
        new(){ Item=new(){ Name="Shadow Fiber Cloak", Type=ItemType.Armor,   Rarity=ItemRarity.Legendary,Level=8,BasePrice=62000,IconGlyph="🦺"},Price=62000,Seller="DarkMesh"},
        new(){ Item=new(){ Name="Cyber Eye Mk3",      Type=ItemType.Implant, Rarity=ItemRarity.Rare,     Level=4,BasePrice=9800, IconGlyph="👁"},Price=9800, Seller="BioCorp"},
        new(){ Item=new(){ Name="Nano-Stim X",        Type=ItemType.Consumable,Rarity=ItemRarity.Uncommon,Level=1,BasePrice=350,IconGlyph="💉"},Price=350,  Seller="MedBot"},
        new(){ Item=new(){ Name="Quantum Shard",      Type=ItemType.Material,Rarity=ItemRarity.Epic,     Level=1,BasePrice=4500,IconGlyph="💎"},Price=4500, Seller="StellarMine"},
        new(){ Item=new(){ Name="Pulse Shield v7",    Type=ItemType.Module,  Rarity=ItemRarity.Rare,     Level=3,BasePrice=11200,IconGlyph="🛡"},Price=11200,Seller="DefenceTech"},
    };

    public IEnumerable<MarketListing> GetListings() => _listings;

    public bool BuyItem(string id, out string error)
    {
        var l = _listings.FirstOrDefault(x => x.Id == id);
        if (l == null) { error = "Listing not found."; return false; }
        var p = pd.GetCurrentPlayer();
        if (p.Gold < l.Price) { error = "Insufficient Gold."; return false; }
        p.Gold -= l.Price; p.Inventory.Add(l.Item); _listings.Remove(l);
        error = string.Empty; return true;
    }

    public bool SellItem(string id, long price, out string error)
    {
        var p = pd.GetCurrentPlayer();
        var item = p.Inventory.FirstOrDefault(i => i.Id == id && !i.IsEquipped);
        if (item == null) { error = "Item not found or is equipped."; return false; }
        p.Gold += item.SellPrice; p.Inventory.Remove(item);
        error = string.Empty; return true;
    }
}
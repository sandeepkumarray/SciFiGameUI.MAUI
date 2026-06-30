using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public sealed class PlayerService : IPlayerService
{
    private readonly ISaveGameService _save;
    public PlayerProfile Player => _save.Current.Player;

    public PlayerService(ISaveGameService save) => _save = save;

    public void UpdateCustomization(PlayerCustomization customization)
        => Player.Customization = customization.DeepClone();

    public void AddGold(long amount) => Player.Wallet.Gold += amount;

    public bool SpendGold(long amount)
    {
        if (Player.Wallet.Gold < amount) return false;
        Player.Wallet.Gold -= amount;
        return true;
    }
}

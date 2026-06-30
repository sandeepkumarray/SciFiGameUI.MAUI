using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public interface IPlayerService
{
    PlayerProfile Player { get; }
    void UpdateCustomization(PlayerCustomization customization);
    void AddGold(long amount);
    bool SpendGold(long amount);
}

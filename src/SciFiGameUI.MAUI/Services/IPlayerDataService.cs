using SciFiGameUI.MAUI.Models;
namespace SciFiGameUI.MAUI.Services;

public interface IPlayerDataService
{
    PlayerModel GetCurrentPlayer();
    bool ValidateLogin(string u, string p);
}
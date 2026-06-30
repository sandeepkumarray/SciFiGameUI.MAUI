using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Repositories;

public interface IPlayerRepository
{
    Task<SaveGameData> LoadAsync();
    Task SaveAsync(SaveGameData data);
}

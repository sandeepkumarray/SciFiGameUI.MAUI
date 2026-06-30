using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public interface ISaveGameService
{
    SaveGameData Current { get; }
    Task<SaveGameData> LoadAsync();
    Task SaveAsync();
    Task SaveAsync(SaveGameData data);
}

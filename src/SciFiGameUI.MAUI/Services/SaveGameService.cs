using System;
using System.IO;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Repositories;

namespace SciFiGameUI.MAUI.Services;

public sealed class SaveGameService : ISaveGameService
{
    private readonly IPlayerRepository _repo;
    public SaveGameData Current { get; private set; } = new();

    public SaveGameService(IPlayerRepository repo) => _repo = repo;

    public async Task<SaveGameData> LoadAsync()
    {
        Current = await _repo.LoadAsync();
        return Current;
    }

    public async Task SaveAsync()
    {
        Current.LastSavedUtc = DateTimeOffset.UtcNow;
        await _repo.SaveAsync(Current);
    }

    public async Task SaveAsync(SaveGameData data)
    {
        Current = data;
        await SaveAsync();
    }
}
